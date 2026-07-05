namespace ExpenseManager.Domain.Entities;

public class UserGroup
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Company? Company { get; set; }
    public User? CreatedByUser { get; set; }
    public ICollection<UserGroupMember> Members { get; set; } = new List<UserGroupMember>();
}

public class UserGroupMember
{
    public Guid Id { get; set; }
    public Guid UserGroupId { get; set; }
    public Guid UserId { get; set; }

    public UserGroup? UserGroup { get; set; }
    public User? User { get; set; }
}
