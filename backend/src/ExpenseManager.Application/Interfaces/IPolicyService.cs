using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Interfaces;

public interface IPolicyService
{
    Task<PolicyValidationResult> ValidateExpenseAsync(Guid companyId, CreateExpenseRequest expense, CancellationToken cancellationToken = default);
}
