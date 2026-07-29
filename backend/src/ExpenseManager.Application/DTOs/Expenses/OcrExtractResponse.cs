namespace ExpenseManager.Application.DTOs.Expenses;

public class OcrExtractResponse
{
    // Existing — kept for backward compatibility, do not rename.
    public decimal? Amount { get; set; }
    public DateTime? ExpenseDate { get; set; }
    public string? Merchant { get; set; }
    public string RawText { get; set; } = string.Empty;

    public bool Available { get; set; } = true;
    public string Provider { get; set; } = string.Empty; // "Claude" | "GoogleVision" | "DianQr" | "None"
    public decimal? Subtotal { get; set; }
    public decimal? TaxAmount { get; set; }
    public string? Currency { get; set; }
    public string? MerchantTaxId { get; set; }
    public string? InvoiceNumber { get; set; }
    public string? Cufe { get; set; }
    public string? SuggestedCategory { get; set; }
    public Dictionary<string, double> FieldConfidence { get; set; } = new();
    public double OverallConfidence { get; set; }
    public string? Warning { get; set; }
}
