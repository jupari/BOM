namespace ExpenseManager.Application.DTOs.Admin;

public class UpdateUserModulesRequest
{
    public List<string> Modules { get; set; } = new();
}
