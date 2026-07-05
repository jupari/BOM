namespace ExpenseManager.Application.DTOs.Expenses;

public class OcrExtractResponse
{
    public decimal? Amount { get; set; }
    public DateTime? ExpenseDate { get; set; }
    public string? Merchant { get; set; }
    public string RawText { get; set; } = string.Empty;
}
