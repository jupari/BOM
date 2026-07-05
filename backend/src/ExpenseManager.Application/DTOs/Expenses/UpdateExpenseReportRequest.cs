namespace ExpenseManager.Application.DTOs.Expenses;

using System.ComponentModel.DataAnnotations;

public class UpdateExpenseReportRequest
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "PeriodMonth is required")]
    public DateTime PeriodMonth { get; set; }
}
