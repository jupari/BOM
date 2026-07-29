using MediatR;
using ExpenseManager.Application.Features.Reports.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Reports.Handlers;

public class GenerateMonthlyReportQueryHandler : IRequestHandler<GenerateMonthlyReportQuery, byte[]>
{
    private readonly IReportService _reportService;

    public GenerateMonthlyReportQueryHandler(IReportService reportService)
    {
        _reportService = reportService;
    }

    public async Task<byte[]> Handle(GenerateMonthlyReportQuery request, CancellationToken cancellationToken)
    {
        if (request.Format.ToLower() == "excel")
        {
            return await _reportService.GenerateExcelAsync(request.UserId, request.CompanyId, request.Month, request.CompanyName, request.Statuses, cancellationToken);
        }
        else
        {
            return await _reportService.GeneratePdfAsync(request.UserId, request.CompanyId, request.Month, request.CompanyName, request.Statuses, cancellationToken);
        }
    }
}
