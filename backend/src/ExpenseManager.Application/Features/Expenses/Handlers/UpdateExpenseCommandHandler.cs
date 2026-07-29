using MediatR;
using ExpenseManager.Application.Features.Expenses.Commands;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Expenses.Handlers;

public class UpdateExpenseCommandHandler : IRequestHandler<UpdateExpenseCommand, ExpenseResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReceiptUrlResolver _urlResolver;
    private readonly IAuditService _auditService;

    public UpdateExpenseCommandHandler(IUnitOfWork unitOfWork, IReceiptUrlResolver urlResolver, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _urlResolver = urlResolver;
        _auditService = auditService;
    }

    public async Task<ExpenseResponse> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
    {
        var expense = await _unitOfWork.Expenses.GetByIdAsync(request.ExpenseId, cancellationToken);
        if (expense == null)
        {
            throw new InvalidOperationException($"Expense with id {request.ExpenseId} not found");
        }

        // Verify the expense belongs to a report of the current user
        var report = await _unitOfWork.ExpenseReports.GetByIdAsync(expense.ReportId, cancellationToken);
        if (report == null || report.UserId != request.UserId)
        {
            throw new InvalidOperationException("You don't have permission to update this expense");
        }

        // Cannot update expenses in submitted or approved reports
        if (report.Status != ExpenseReportStatus.Draft)
        {
            throw new InvalidOperationException($"Cannot update expenses in a report with status {report.Status}");
        }

        var previousAmount = expense.Amount;
        var previousCategory = expense.Category;

        // Update expense
        expense.Category = request.Category;
        expense.Amount = request.Amount;
        expense.Currency = request.Currency;
        expense.ExpenseDate = DateTime.SpecifyKind(request.ExpenseDate, DateTimeKind.Utc);
        expense.Description = request.Description;
        expense.KmTraveled = request.KmTraveled;
        expense.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Expenses.Update(expense);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (report.User != null)
        {
            await _auditService.LogAsync(report.User.CompanyId, report.User.Id, report.User.Email, "ExpenseUpdated",
                entityType: "Expense", entityId: expense.Id,
                details: $"amount={previousAmount}->{expense.Amount}; category={previousCategory}->{expense.Category}",
                cancellationToken: cancellationToken);
        }

        return new ExpenseResponse
        {
            Id = expense.Id,
            ReportId = expense.ReportId,
            Category = expense.Category,
            Amount = expense.Amount,
            Currency = expense.Currency,
            ExpenseDate = expense.ExpenseDate,
            Description = expense.Description,
            ReceiptUrl = _urlResolver.Resolve(expense.ReceiptUrl),
            KmTraveled = expense.KmTraveled,
            CreatedAt = expense.CreatedAt,
            UpdatedAt = expense.UpdatedAt
        };
    }
}
