using MediatR;

namespace ExpenseManager.Application.Features.Expenses.Commands;

public class DeleteExpenseCommand : IRequest<bool>
{
    public Guid ExpenseId { get; set; }
    public Guid UserId { get; set; }
}
