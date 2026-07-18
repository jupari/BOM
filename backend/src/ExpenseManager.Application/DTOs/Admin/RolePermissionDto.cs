namespace ExpenseManager.Application.DTOs.Admin;

public class RolePermissionDto
{
    public string Role { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
}

public class RolePermissionsResponse
{
    public List<RolePermissionDto> Permissions { get; set; } = new();
}
