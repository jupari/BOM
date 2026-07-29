using FluentValidation;
using ExpenseManager.Application.Features.Expenses.Commands;

namespace ExpenseManager.Application.Features.Expenses.Validators;

public class CreateExpenseCommandValidator : AbstractValidator<CreateExpenseCommand>
{
    public CreateExpenseCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required");

        RuleFor(x => x.ReportId)
            .NotEmpty().WithMessage("ReportId is required");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required")
            .MaximumLength(100).WithMessage("Category cannot exceed 100 characters");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than 0")
            .LessThanOrEqualTo(99999999.99m).WithMessage("Amount cannot exceed 99,999,999.99");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("Currency is required")
            .Length(3).WithMessage("Currency must be 3 characters (e.g., COP, USD, EUR)");

        RuleFor(x => x.ExpenseDate)
            .NotEmpty().WithMessage("ExpenseDate is required")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("ExpenseDate cannot be in the future");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters");

        RuleFor(x => x.KmTraveled)
            .GreaterThan(0).When(x => x.KmTraveled.HasValue)
            .WithMessage("KmTraveled must be greater than 0 if provided")
            .LessThanOrEqualTo(99999.99m).When(x => x.KmTraveled.HasValue)
            .WithMessage("KmTraveled cannot exceed 99,999.99");

        RuleFor(x => x.OcrDataJson)
            .MaximumLength(8000).WithMessage("OcrDataJson cannot exceed 8000 characters");
    }
}
