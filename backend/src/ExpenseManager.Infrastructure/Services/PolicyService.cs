using Microsoft.Extensions.Logging;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Services;

public class PolicyService : IPolicyService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<PolicyService> _logger;

    public PolicyService(IUnitOfWork unitOfWork, ILogger<PolicyService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<PolicyValidationResult> ValidateExpenseAsync(Guid companyId, CreateExpenseRequest expense, CancellationToken cancellationToken = default)
    {
        var result = new PolicyValidationResult();

        try
        {
            var policies = await _unitOfWork.ExpensePolicies.GetByCompanyIdAsync(companyId, cancellationToken);

            if (!policies.Any())
            {
                _logger.LogInformation("No policies configured for company {CompanyId}", companyId);
                return result;
            }

            var policy = policies.FirstOrDefault(p => p.Category == expense.Category);

            if (policy == null)
            {
                result.Warnings.Add($"No policy configured for category '{expense.Category}'");
                return result;
            }

            if (expense.Amount > policy.MaxPerExpense)
            {
                result.Warnings.Add($"Expense amount (${expense.Amount}) exceeds max per transaction (${policy.MaxPerExpense}) for category '{expense.Category}'");
            }

            if (expense.Amount > policy.MaxDailyAmount)
            {
                result.Warnings.Add($"Expense amount (${expense.Amount}) exceeds max daily amount (${policy.MaxDailyAmount}) for category '{expense.Category}'");
            }

            if (policy.RequiresReceiptAbove > 0 && expense.Amount > policy.RequiresReceiptAbove)
            {
                if (string.IsNullOrEmpty(expense.Description))
                {
                    result.Warnings.Add($"Receipt or description required for amounts above ${policy.RequiresReceiptAbove} in category '{expense.Category}'");
                }
            }

            _logger.LogInformation("Policy validation completed for expense {Category} - {Amount} {Currency}",
                expense.Category, expense.Amount, expense.Currency);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating expense against policies");
            result.Errors.Add("Error validating policies");
        }

        return result;
    }
}
