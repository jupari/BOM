using MediatR;
using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Features.Expenses.Commands;

public class CreateExpenseCommand : IRequest<ExpenseResponse>
{
    public Guid UserId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid ReportId { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "COP";
    public DateTime ExpenseDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal? KmTraveled { get; set; }
    public string? OcrDataJson { get; set; }
}
