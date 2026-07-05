using MediatR;
using ExpenseManager.Application.Features.Approvals.Queries;
using ExpenseManager.Application.DTOs.Approvals;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Approvals.Handlers;

public class GetPendingApprovalsQueryHandler : IRequestHandler<GetPendingApprovalsQuery, List<PendingApprovalResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReceiptUrlResolver _urlResolver;

    public GetPendingApprovalsQueryHandler(IUnitOfWork unitOfWork, IReceiptUrlResolver urlResolver)
    {
        _unitOfWork = unitOfWork;
        _urlResolver = urlResolver;
    }

    public async Task<List<PendingApprovalResponse>> Handle(GetPendingApprovalsQuery request, CancellationToken cancellationToken)
    {
        var reports = await _unitOfWork.ExpenseReports.GetPendingByCompanyIdAsync(
            request.CompanyId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        return reports.Select(r => new PendingApprovalResponse
        {
            ReportId = r.Id,
            EmployeeName = r.User?.Name ?? "Unknown",
            EmployeeEmail = r.User?.Email ?? "Unknown",
            Title = r.Title,
            Status = r.Status.ToString(),
            PeriodMonth = r.PeriodMonth,
            SubmittedAt = r.SubmittedAt,
            ExpenseCount = r.Expenses.Count,
            TotalAmount = r.Expenses.Sum(e => e.Amount),
            Expenses = r.Expenses.Select(e => new ExpenseResponse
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
        }).ToList();
    }
}
