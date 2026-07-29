namespace ExpenseManager.Application.DTOs.Expenses;

using System.ComponentModel.DataAnnotations;

public class CreateExpenseRequest
{
    [Required(ErrorMessage = "ReportId is required")]
    [CustomValidation(typeof(CreateExpenseRequest), nameof(ValidateReportId))]
    public Guid ReportId { get; set; }
    
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "COP";
    public DateTime ExpenseDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal? KmTraveled { get; set; }

    /// <summary>Raw extraction result from POST /expenses/ocr, echoed back at create time for audit. Not user-editable data — corrections live in Category/Amount/etc.</summary>
    public string? OcrDataJson { get; set; }

    public static ValidationResult? ValidateReportId(Guid reportId, ValidationContext context)
    {
        if (reportId == Guid.Empty)
        {
            return new ValidationResult("ReportId cannot be empty");
        }
        return ValidationResult.Success;
    }
}
