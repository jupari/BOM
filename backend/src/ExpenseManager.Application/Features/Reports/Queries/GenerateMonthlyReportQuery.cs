using MediatR;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Reports.Queries;

public class GenerateMonthlyReportQuery : IRequest<byte[]>
{
    public Guid? UserId { get; set; }
    public Guid CompanyId { get; set; }
    public DateTime Month { get; set; }
    public string Format { get; set; } = "pdf";
    public string? CompanyName { get; set; }
    public IEnumerable<ExpenseReportStatus>? Statuses { get; set; }
}
