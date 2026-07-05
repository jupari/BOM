namespace ExpenseManager.Domain.Entities;

public class Expense
{
    public Guid Id { get; set; }
    public Guid ReportId { get; set; }
    public ExpenseReport? Report { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "COP";
    public DateTime ExpenseDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ReceiptUrl { get; set; }
    public string? OcrDataJson { get; set; }
    public decimal? KmTraveled { get; set; }
    public Guid? VisitId { get; set; }
    public Visit? Visit { get; set; }
    public bool PolicyViolation { get; set; } = false;
    public string? ViolationMessage { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
