namespace ExpenseManager.Application.DTOs.Expenses;

public class PolicyValidationResult
{
    public bool IsValid { get; set; } = true;
    public List<string> Warnings { get; set; } = new();
    public List<string> Errors { get; set; } = new();
}
