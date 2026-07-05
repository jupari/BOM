using MediatR;
using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Features.Expenses.Commands;

public class ValidatePoliciesCommand : IRequest<PolicyValidationResult>
{
    public Guid CompanyId { get; set; }
    public CreateExpenseRequest Expense { get; set; } = new();
}
