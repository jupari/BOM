using MediatR;
using ExpenseManager.Application.Features.Expenses.Queries;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Expenses.Handlers;

public class GetExpensesListQueryHandler : IRequestHandler<GetExpensesListQuery, ExpenseListResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReceiptUrlResolver _urlResolver;

    public GetExpensesListQueryHandler(IUnitOfWork unitOfWork, IReceiptUrlResolver urlResolver)
    {
        _unitOfWork = unitOfWork;
        _urlResolver = urlResolver;
    }

    public async Task<ExpenseListResponse> Handle(GetExpensesListQuery request, CancellationToken cancellationToken)
    {
        List<ExpenseReport> reports;

        if (request.IsPrivileged)
        {
            reports = await _unitOfWork.ExpenseReports.GetAllByCompanyIdAsync(request.CompanyId, 1, int.MaxValue, cancellationToken);
        }
        else
        {
            reports = await _unitOfWork.ExpenseReports.GetByUserIdAsync(request.UserId!.Value, 1, int.MaxValue, cancellationToken);
        }

        var categoryFilter = request.Categories?
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(c => c.Trim().ToUpper())
            .ToHashSet();

        var statusFilter = request.Statuses?
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim().ToUpper())
            .ToHashSet();

        var query = reports
            .SelectMany(r => r.Expenses.Select(e => new { Expense = e, Report = r }))
            .Where(x =>
                (request.StartDate == null || x.Expense.ExpenseDate >= request.StartDate) &&
                (request.EndDate == null || x.Expense.ExpenseDate < request.EndDate.Value.AddDays(1)) &&
                (request.MinAmount == null || x.Expense.Amount >= request.MinAmount) &&
                (request.MaxAmount == null || x.Expense.Amount <= request.MaxAmount) &&
                (categoryFilter == null || categoryFilter.Count == 0 || categoryFilter.Contains(x.Expense.Category.ToUpper())) &&
                (statusFilter == null || statusFilter.Count == 0 || statusFilter.Contains(x.Report.Status.ToString().ToUpper())) &&
                (request.EmployeeId == null || x.Report.UserId == request.EmployeeId) &&
                (request.PolicyViolationOnly != true || x.Expense.PolicyViolation) &&
                (string.IsNullOrEmpty(request.Search) ||
                    x.Expense.Description.Contains(request.Search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Report.User?.Name ?? string.Empty).Contains(request.Search, StringComparison.OrdinalIgnoreCase))
            );

        var ordered = request.SortBy?.ToLower() switch
        {
            "amount" => request.SortOrder?.ToLower() == "asc"
                ? query.OrderBy(x => x.Expense.Amount)
                : query.OrderByDescending(x => x.Expense.Amount),
            _ => request.SortOrder?.ToLower() == "asc"
                ? query.OrderBy(x => x.Expense.ExpenseDate)
                : query.OrderByDescending(x => x.Expense.ExpenseDate)
        };

        var totalCount = ordered.Count();
        var paged = ordered
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var items = paged.Select(x => new ExpenseListItemResponse
        {
            Id = x.Expense.Id,
            ReportId = x.Expense.ReportId,
            Category = x.Expense.Category,
            Amount = x.Expense.Amount,
            Currency = x.Expense.Currency,
            Date = x.Expense.ExpenseDate,
            Description = x.Expense.Description,
            ReceiptUrl = _urlResolver.Resolve(x.Expense.ReceiptUrl),
            KmTraveled = x.Expense.KmTraveled,
            EmployeeName = x.Report.User?.Name ?? string.Empty,
            ReportStatus = x.Report.Status.ToString().ToUpper(),
            PolicyViolation = x.Expense.PolicyViolation,
            ViolationMessage = x.Expense.ViolationMessage
        }).ToList();

        return new ExpenseListResponse
        {
            Items = items,
            TotalCount = totalCount
        };
    }
}
