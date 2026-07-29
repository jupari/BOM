using MediatR;
using ExpenseManager.Application.Features.Approvals.Commands;
using ExpenseManager.Application.DTOs.Approvals;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Application.Services;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Approvals.Handlers;

public class RejectReportCommandHandler : IRequestHandler<RejectReportCommand, ApprovalResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly INotificationService _notificationService;
    private readonly IAuditService _auditService;

    public RejectReportCommandHandler(IUnitOfWork unitOfWork, IEmailService emailService, INotificationService notificationService, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _notificationService = notificationService;
        _auditService = auditService;
    }

    public async Task<ApprovalResponse> Handle(RejectReportCommand request, CancellationToken cancellationToken)
    {
        var report = await _unitOfWork.ExpenseReports.GetByIdAsync(request.ReportId, cancellationToken);
        if (report == null)
        {
            throw new InvalidOperationException($"Report {request.ReportId} not found");
        }

        if (report.Status != ExpenseReportStatus.Submitted)
        {
            throw new InvalidOperationException($"Cannot reject report with status {report.Status}");
        }

        if (string.IsNullOrWhiteSpace(request.Comment))
        {
            throw new InvalidOperationException("Rejection comment is required");
        }

        var approver = await _unitOfWork.Users.GetByIdAsync(request.ApproverId, cancellationToken);
        if (approver == null)
        {
            throw new InvalidOperationException("Approver not found");
        }

        var approval = new Approval
        {
            Id = Guid.NewGuid(),
            ReportId = request.ReportId,
            ApproverId = request.ApproverId,
            Action = ApprovalAction.Rejected,
            Comment = request.Comment,
            CreatedAt = DateTime.UtcNow
        };

        report.Status = ExpenseReportStatus.Rejected;
        report.RejectionComment = request.Comment;
        report.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.ExpenseReports.Update(report);
        _unitOfWork.Approvals.Add(approval);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(approver.CompanyId, approver.Id, approver.Email, "ReportRejected",
            entityType: "ExpenseReport", entityId: report.Id, details: request.Comment, cancellationToken: cancellationToken);

        var employee = await _unitOfWork.Users.GetByIdAsync(report.UserId, cancellationToken);
        if (employee != null)
        {
            var totalAmount = report.Expenses.Sum(e => e.Amount).ToString("F2");
            var emailBody = EmailTemplateGenerator.RejectedReportTemplate(
                employee.Name,
                report.Title,
                totalAmount,
                request.Comment);

            _ = _emailService.SendAsync(employee.Email, employee.Name, "Reporte de Gastos Rechazado", emailBody, cancellationToken);
            _ = _notificationService.SendPushAsync(employee.Id, "Reporte Rechazado", $"{report.Title} requiere correcciones",
                new Dictionary<string, string> { { "reportId", report.Id.ToString() }, { "status", "REJECTED" } }, cancellationToken);
        }

        return new ApprovalResponse
        {
            Id = approval.Id,
            ReportId = approval.ReportId,
            ApproverId = approval.ApproverId,
            ApproverName = approver.Name,
            Action = approval.Action.ToString(),
            Comment = approval.Comment,
            CreatedAt = approval.CreatedAt
        };
    }
}
