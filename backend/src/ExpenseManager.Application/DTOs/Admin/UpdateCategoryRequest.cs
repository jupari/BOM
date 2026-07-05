namespace ExpenseManager.Application.DTOs.Admin;

public class UpdateCategoryRequest
{
    public string Label { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
