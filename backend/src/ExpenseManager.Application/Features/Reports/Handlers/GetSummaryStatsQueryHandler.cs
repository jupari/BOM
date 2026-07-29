using MediatR;
using ExpenseManager.Application.Features.Reports.Queries;
using ExpenseManager.Application.DTOs.Reports;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Reports.Handlers;

public class GetSummaryStatsQueryHandler : IRequestHandler<GetSummaryStatsQuery, SummaryStatsResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetSummaryStatsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<SummaryStatsResponse> Handle(GetSummaryStatsQuery request, CancellationToken cancellationToken)
    {
        var startOfMonth = new DateTime(request.Month.Year, request.Month.Month, 1);
        var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

        // GetPendingByCompanyIdAsync only returns Status == Submitted reports, which made
        // ApprovedReports/RejectedReports always read 0 on the company-wide path.
        var reports = request.UserId.HasValue
            ? await _unitOfWork.ExpenseReports.GetByUserIdAsync(request.UserId.Value, 1, int.MaxValue, cancellationToken)
            : await _unitOfWork.ExpenseReports.GetAllByCompanyIdAsync(request.CompanyId, 1, int.MaxValue, cancellationToken);

        var reportsInMonth = reports
            .Where(r => r.PeriodMonth >= startOfMonth && r.PeriodMonth <= endOfMonth)
            .ToList();

        var expenses = reportsInMonth
            .SelectMany(r => r.Expenses)
            .Where(e => e.ExpenseDate >= startOfMonth && e.ExpenseDate <= endOfMonth)
            .ToList();

        var categoryTotals = expenses
            .GroupBy(e => e.Category)
            .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));

        var totalAmount = expenses.Sum(e => e.Amount);

        return new SummaryStatsResponse
        {
            Month = request.Month,
            TotalExpenses = totalAmount,
            ExpenseCount = expenses.Count,
            CategoryTotals = categoryTotals,
            TopCategory = categoryTotals.OrderByDescending(x => x.Value).FirstOrDefault().Key ?? "N/A",
            TopCategoryAmount = categoryTotals.OrderByDescending(x => x.Value).FirstOrDefault().Value,
            PendingApprovals = reportsInMonth.Count(r => r.Status == ExpenseReportStatus.Submitted),
            ApprovedReports = reportsInMonth.Count(r => r.Status == ExpenseReportStatus.Approved),
            RejectedReports = reportsInMonth.Count(r => r.Status == ExpenseReportStatus.Rejected),
            AverageExpense = expenses.Any() ? expenses.Average(e => e.Amount) : 0
        };
    }
}
