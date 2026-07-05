namespace ExpenseManager.Application.DTOs.Admin;

public class CreateCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
}
