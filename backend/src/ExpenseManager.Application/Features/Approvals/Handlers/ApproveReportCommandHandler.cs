using MediatR;
using ExpenseManager.Application.Features.Approvals.Commands;
using ExpenseManager.Application.DTOs.Approvals;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Application.Services;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Approvals.Handlers;

public class ApproveReportCommandHandler : IRequestHandler<ApproveReportCommand, ApprovalResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly INotificationService _notificationService;
    private readonly IAuditService _auditService;

    public ApproveReportCommandHandler(IUnitOfWork unitOfWork, IEmailService emailService, INotificationService notificationService, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _notificationService = notificationService;
        _auditService = auditService;
    }

    public async Task<ApprovalResponse> Handle(ApproveReportCommand request, CancellationToken cancellationToken)
    {
        var report = await _unitOfWork.ExpenseReports.GetByIdAsync(request.ReportId, cancellationToken);
        if (report == null)
        {
            throw new InvalidOperationException($"Report {request.ReportId} not found");
        }

        if (report.Status != ExpenseReportStatus.Submitted)
        {
            throw new InvalidOperationException($"Cannot approve report with status {report.Status}");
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
            Action = ApprovalAction.Approved,
            Comment = request.Comment ?? string.Empty,
            CreatedAt = DateTime.UtcNow
        };

        report.Status = ExpenseReportStatus.Approved;
        report.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.ExpenseReports.Update(report);
        _unitOfWork.Approvals.Add(approval);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(approver.CompanyId, approver.Id, approver.Email, "ReportApproved",
            entityType: "ExpenseReport", entityId: report.Id,
            details: $"totalAmount={report.Expenses.Sum(e => e.Amount)}; comment={approval.Comment}",
            cancellationToken: cancellationToken);

        var employee = await _unitOfWork.Users.GetByIdAsync(report.UserId, cancellationToken);
        if (employee != null)
        {
            var totalAmount = report.Expenses.Sum(e => e.Amount).ToString("F2");
            var emailBody = EmailTemplateGenerator.ApprovedReportTemplate(
                employee.Name,
                report.Title,
                totalAmount,
                approval.Comment);

            _ = _emailService.SendAsync(employee.Email, employee.Name, "Reporte de Gastos Aprobado", emailBody, cancellationToken);
            _ = _notificationService.SendPushAsync(employee.Id, "Reporte Aprobado", $"{report.Title} ha sido aprobado",
                new Dictionary<string, string> { { "reportId", report.Id.ToString() }, { "status", "APPROVED" } }, cancellationToken);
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
