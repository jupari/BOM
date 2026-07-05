namespace ExpenseManager.Application.DTOs.Expenses;

using System.ComponentModel.DataAnnotations;

public class ToggleReportStatusRequest
{
    [Required(ErrorMessage = "IsActive is required")]
    public bool IsActive { get; set; }
}
