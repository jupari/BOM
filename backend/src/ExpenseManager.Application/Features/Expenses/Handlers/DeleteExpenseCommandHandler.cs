using MediatR;
using ExpenseManager.Application.Features.Expenses.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Expenses.Handlers;

public class DeleteExpenseCommandHandler : IRequestHandler<DeleteExpenseCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteExpenseCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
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
            throw new InvalidOperationException("You don't have permission to delete this expense");
        }

        // Cannot delete expenses in submitted or approved reports
        if (report.Status != ExpenseReportStatus.Draft)
        {
            throw new InvalidOperationException($"Cannot delete expenses in a report with status {report.Status}");
        }

        _unitOfWork.Expenses.Delete(expense);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
