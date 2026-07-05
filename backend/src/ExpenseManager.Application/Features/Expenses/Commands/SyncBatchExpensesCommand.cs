using MediatR;
using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Features.Expenses.Commands;

public class SyncBatchExpensesCommand : IRequest<SyncBatchResponse>
{
    public Guid UserId { get; set; }
    public List<SyncExpenseRequest> Expenses { get; set; } = new();
}
