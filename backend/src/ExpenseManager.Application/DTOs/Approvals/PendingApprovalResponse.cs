using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.DTOs.Approvals;

public class PendingApprovalResponse
{
    public Guid ReportId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime PeriodMonth { get; set; }
    public DateTime SubmittedAt { get; set; }
    public int ExpenseCount { get; set; }
    public decimal TotalAmount { get; set; }

    /// <summary>Surfaced at list level so the approver doesn't have to open every report to find out — was previously only visible per-expense inside the panel.</summary>
    public bool HasPolicyViolation { get; set; }

    /// <summary>Concatenated violation reasons from the report's flagged expenses, for a row-level tooltip.</summary>
    public string? PolicyViolationSummary { get; set; }

    public List<ExpenseResponse> Expenses { get; set; } = new();
}
