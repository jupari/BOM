using MediatR;
using ExpenseManager.Application.Features.Approvals.Commands;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Approvals.Handlers;

public class SubmitReportCommandHandler : IRequestHandler<SubmitReportCommand, ExpenseReportResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReceiptUrlResolver _urlResolver;
    private readonly IAuditService _auditService;

    public SubmitReportCommandHandler(IUnitOfWork unitOfWork, IReceiptUrlResolver urlResolver, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _urlResolver = urlResolver;
        _auditService = auditService;
    }

    public async Task<ExpenseReportResponse> Handle(SubmitReportCommand request, CancellationToken cancellationToken)
    {
        var report = await _unitOfWork.ExpenseReports.GetByIdAsync(request.ReportId, cancellationToken);
        if (report == null)
        {
            throw new InvalidOperationException($"Report {request.ReportId} not found");
        }

        if (report.UserId != request.UserId)
        {
            throw new InvalidOperationException("You don't have permission to submit this report");
        }

        if (report.Status != ExpenseReportStatus.Draft)
        {
            throw new InvalidOperationException($"Cannot submit report with status {report.Status}");
        }

        if (!report.Expenses.Any())
        {
            throw new InvalidOperationException("Cannot submit report without expenses");
        }

        report.Status = ExpenseReportStatus.Submitted;
        report.SubmittedAt = DateTime.UtcNow;
        report.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.ExpenseReports.Update(report);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // request.Comment used to be accepted by the endpoint and silently discarded —
        // there's no report field for it yet, so it's captured here in the audit trail.
        if (report.User != null)
        {
            await _auditService.LogAsync(report.User.CompanyId, report.User.Id, report.User.Email, "ReportSubmitted",
                entityType: "ExpenseReport", entityId: report.Id,
                details: string.IsNullOrWhiteSpace(request.Comment) ? null : $"comment={request.Comment}",
                cancellationToken: cancellationToken);
        }

        return new ExpenseReportResponse
        {
            Id = report.Id,
            Title = report.Title,
            Status = report.Status.ToString(),
            PeriodMonth = report.PeriodMonth,
            ExpenseCount = report.Expenses.Count,
            TotalAmount = report.Expenses.Sum(e => e.Amount),
            CreatedAt = report.CreatedAt,
            SubmittedAt = report.SubmittedAt,
            Expenses = report.Expenses.Select(e => new ExpenseResponse
            {
                Id = e.Id,
                ReportId = e.ReportId,
                Category = e.Category,
                Amount = e.Amount,
                Currency = e.Currency,
                ExpenseDate = e.ExpenseDate,
                Description = e.Description,
                ReceiptUrl = _urlResolver.Resolve(e.ReceiptUrl),
                KmTraveled = e.KmTraveled,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt
            }).ToList()
        };
    }
}
