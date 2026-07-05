namespace ExpenseManager.Domain.Entities;

public class SurveyAssignment
{
    public Guid Id { get; set; }
    public Guid SurveyId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid? UserId { get; set; }
    public Guid? UserGroupId { get; set; }
    public Guid AssignedByUserId { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    public Survey? Survey { get; set; }
    public User? User { get; set; }
    public UserGroup? UserGroup { get; set; }
}
