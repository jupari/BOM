namespace ExpenseManager.Application.DTOs.Expenses;

public class ExpenseResponse
{
    public Guid Id { get; set; }
    public Guid ReportId { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime ExpenseDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ReceiptUrl { get; set; }
    public decimal? KmTraveled { get; set; }

    /// <summary>Read-only, derived from OcrDataJson at response time — not a stored column.</summary>
    public string? Merchant { get; set; }
    public decimal? TaxAmount { get; set; }

    public bool PolicyViolation { get; set; }
    public string? ViolationMessage { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
