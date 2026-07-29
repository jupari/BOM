using MediatR;
using ExpenseManager.Application.DTOs.Approvals;
using ExpenseManager.Application.Features.Approvals.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Approvals.Handlers;

public class GetApprovalReportDetailQueryHandler : IRequestHandler<GetApprovalReportDetailQuery, ReportDetailResponse?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReceiptUrlResolver _urlResolver;

    public GetApprovalReportDetailQueryHandler(IUnitOfWork unitOfWork, IReceiptUrlResolver urlResolver)
    {
        _unitOfWork = unitOfWork;
        _urlResolver = urlResolver;
    }

    public async Task<ReportDetailResponse?> Handle(GetApprovalReportDetailQuery request, CancellationToken cancellationToken)
    {
        var report = await _unitOfWork.ExpenseReports.GetByIdAsync(request.ReportId, cancellationToken);
        if (report == null)
        {
            return null;
        }

        return new ReportDetailResponse
        {
            Id = report.Id,
            UserId = report.UserId,
            Title = report.Title,
            Status = report.Status.ToString(),
            PeriodMonth = report.PeriodMonth,
            TotalAmount = report.Expenses.Sum(e => e.Amount),
            Currency = report.Expenses.FirstOrDefault()?.Currency ?? "COP",
            CreatedAt = report.CreatedAt,
            SubmittedAt = report.SubmittedAt == default ? null : report.SubmittedAt,
            RejectionComment = report.RejectionComment,
            EmployeeName = report.User?.Name ?? string.Empty,
            EmployeeEmail = report.User?.Email ?? string.Empty,
            Expenses = report.Expenses.Select(e => new ReportDetailExpenseResponse
            {
                Id = e.Id,
                Category = e.Category,
                Amount = e.Amount,
                Currency = e.Currency,
                Date = e.ExpenseDate,
                Description = e.Description,
                ReceiptUrl = _urlResolver.Resolve(e.ReceiptUrl),
                PolicyViolation = e.PolicyViolation,
                ViolationMessage = e.ViolationMessage
            }).ToList()
        };
    }
}
