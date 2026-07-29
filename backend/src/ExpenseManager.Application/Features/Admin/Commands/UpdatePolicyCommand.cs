using MediatR;
using ExpenseManager.Application.DTOs.Admin;

namespace ExpenseManager.Application.Features.Admin.Commands;

public class UpdatePolicyCommand : IRequest<PolicyResponse>
{
    public Guid PolicyId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid AdminUserId { get; set; }
    public string AdminEmail { get; set; } = string.Empty;
    public decimal MaxDailyAmount { get; set; }
    public decimal MaxPerExpense { get; set; }
    public decimal RequiresReceiptAbove { get; set; }
}
