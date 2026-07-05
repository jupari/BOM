using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.DTOs.Approvals;

public class ApprovalResponse
{
    public Guid Id { get; set; }
    public Guid ReportId { get; set; }
    public Guid ApproverId { get; set; }
    public string ApproverName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
