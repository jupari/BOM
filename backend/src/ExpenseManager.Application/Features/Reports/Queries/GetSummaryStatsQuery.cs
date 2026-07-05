using MediatR;
using ExpenseManager.Application.DTOs.Reports;

namespace ExpenseManager.Application.Features.Reports.Queries;

public class GetSummaryStatsQuery : IRequest<SummaryStatsResponse>
{
    public Guid? UserId { get; set; }
    public Guid CompanyId { get; set; }
    public DateTime Month { get; set; }
}
