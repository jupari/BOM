namespace ExpenseManager.Application.DTOs.UserGroups;

public class UserGroupMemberDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
}

public class UserGroupDto
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<UserGroupMemberDto> Members { get; set; } = new();
}

public class UserGroupListResponse
{
    public List<UserGroupDto> Items { get; set; } = new();
}

public class CreateUserGroupRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<Guid> UserIds { get; set; } = new();
}

public class UpdateUserGroupRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<Guid> UserIds { get; set; } = new();
}
