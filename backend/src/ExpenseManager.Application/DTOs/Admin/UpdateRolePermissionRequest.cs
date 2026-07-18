namespace ExpenseManager.Application.DTOs.Admin;

public class UpdateRolePermissionRequest
{
    public string Role { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
}
