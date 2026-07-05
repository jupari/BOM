using FluentValidation;
using ExpenseManager.Application.Features.Expenses.Commands;

namespace ExpenseManager.Application.Features.Expenses.Validators;

public class ToggleReportStatusCommandValidator : AbstractValidator<ToggleReportStatusCommand>
{
    public ToggleReportStatusCommandValidator()
    {
        RuleFor(x => x.ReportId)
            .NotEmpty().WithMessage("Report ID is required");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");
    }
}
