using MediatR;
using ExpenseManager.Application.Features.Approvals.Queries;
using ExpenseManager.Application.DTOs.Approvals;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Approvals.Handlers;

public class GetPendingApprovalsQueryHandler : IRequestHandler<GetPendingApprovalsQuery, PendingApprovalListResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReceiptUrlResolver _urlResolver;

    public GetPendingApprovalsQueryHandler(IUnitOfWork unitOfWork, IReceiptUrlResolver urlResolver)
    {
        _unitOfWork = unitOfWork;
        _urlResolver = urlResolver;
    }

    public async Task<PendingApprovalListResponse> Handle(GetPendingApprovalsQuery request, CancellationToken cancellationToken)
    {
        var reports = await _unitOfWork.ExpenseReports.GetPendingByCompanyIdAsync(
            request.CompanyId,
            request.PageNumber,
            request.PageSize,
            request.Search,
            request.StartDate,
            request.EndDate,
            request.SortBy,
            request.SortOrder,
            cancellationToken);

        var totalCount = await _unitOfWork.ExpenseReports.CountPendingByCompanyIdAsync(
            request.CompanyId, request.Search, request.StartDate, request.EndDate, cancellationToken);

        var items = reports.Select(r => new PendingApprovalResponse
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
            HasPolicyViolation = r.Expenses.Any(e => e.PolicyViolation),
            PolicyViolationSummary = string.Join("; ", r.Expenses
                .Where(e => e.PolicyViolation && !string.IsNullOrWhiteSpace(e.ViolationMessage))
                .Select(e => e.ViolationMessage)
                .Distinct()) is { Length: > 0 } summary ? summary : null,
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
                PolicyViolation = e.PolicyViolation,
                ViolationMessage = e.ViolationMessage,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt
            }).ToList()
        }).ToList();

        return new PendingApprovalListResponse
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
