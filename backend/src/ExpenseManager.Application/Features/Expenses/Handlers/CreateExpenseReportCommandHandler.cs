using MediatR;
using ExpenseManager.Application.Features.Expenses.Commands;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Expenses.Handlers;

public class CreateExpenseReportCommandHandler : IRequestHandler<CreateExpenseReportCommand, ExpenseReportResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateExpenseReportCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ExpenseReportResponse> Handle(CreateExpenseReportCommand request, CancellationToken cancellationToken)
    {
        var report = new ExpenseReport
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Title = request.Title,
            Status = ExpenseReportStatus.Draft,
            PeriodMonth = request.PeriodMonth,
            CreatedAt = DateTime.UtcNow
        };

        _unitOfWork.ExpenseReports.Add(report);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var assignedUser = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken);

        return new ExpenseReportResponse
        {
            Id = report.Id,
            UserId = report.UserId,
            EmployeeName = assignedUser?.Name ?? string.Empty,
            Title = report.Title,
            Status = report.Status.ToString(),
            PeriodMonth = report.PeriodMonth,
            ExpenseCount = 0,
            TotalAmount = 0,
            CreatedAt = report.CreatedAt,
            SubmittedAt = report.SubmittedAt,
            IsActive = report.IsActive,
            Expenses = new List<ExpenseResponse>()
        };
    }
}
