using FluentValidation;
using ExpenseManager.Application.Features.Expenses.Commands;

namespace ExpenseManager.Application.Features.Expenses.Validators;

public class UpdateExpenseReportCommandValidator : AbstractValidator<UpdateExpenseReportCommand>
{
    public UpdateExpenseReportCommandValidator()
    {
        RuleFor(x => x.ReportId)
            .NotEmpty().WithMessage("Report ID is required");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .Length(3, 200).WithMessage("Title must be between 3 and 200 characters");

        RuleFor(x => x.PeriodMonth)
            .NotEmpty().WithMessage("Period month is required")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Period month cannot be in the future");
    }
}
