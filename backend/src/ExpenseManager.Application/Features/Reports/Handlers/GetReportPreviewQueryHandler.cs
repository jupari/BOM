using MediatR;
using ExpenseManager.Application.Features.Reports.Queries;
using ExpenseManager.Application.DTOs.Reports;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Reports.Handlers;

public class GetReportPreviewQueryHandler : IRequestHandler<GetReportPreviewQuery, ReportPreviewResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetReportPreviewQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ReportPreviewResponse> Handle(GetReportPreviewQuery request, CancellationToken cancellationToken)
    {
        var startOfMonth = new DateTime(request.Month.Year, request.Month.Month, 1);
        var startOfNextMonth = startOfMonth.AddMonths(1);

        var reports = request.EmployeeId.HasValue
            ? await _unitOfWork.ExpenseReports.GetByUserIdAsync(request.EmployeeId.Value, 1, int.MaxValue, cancellationToken)
            : await _unitOfWork.ExpenseReports.GetAllByCompanyIdAsync(request.CompanyId, 1, int.MaxValue, cancellationToken);

        var expenses = reports
            .Where(r => r.PeriodMonth >= startOfMonth && r.PeriodMonth < startOfNextMonth)
            .SelectMany(r => r.Expenses)
            .Where(e => e.ExpenseDate >= startOfMonth && e.ExpenseDate < startOfNextMonth)
            .ToList();

        var totalAmount = expenses.Sum(e => e.Amount);

        var categories = expenses
            .GroupBy(e => e.Category)
            .Select(g => new CategorySummaryDto
            {
                Category = g.Key,
                Amount = g.Sum(e => e.Amount),
                Currency = "COP",
                Percentage = totalAmount > 0 ? Math.Round(g.Sum(e => e.Amount) / totalAmount * 100, 2) : 0,
                ExpenseCount = g.Count()
            })
            .OrderByDescending(c => c.Amount)
            .ToList();

        var monthNames = new[]
        {
            "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
            "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"
        };

        return new ReportPreviewResponse
        {
            Month = monthNames[request.Month.Month - 1],
            Year = request.Month.Year,
            EmployeeName = request.EmployeeName,
            TotalAmount = totalAmount,
            Currency = "COP",
            Categories = categories,
            ExpenseCount = expenses.Count
        };
    }
}
