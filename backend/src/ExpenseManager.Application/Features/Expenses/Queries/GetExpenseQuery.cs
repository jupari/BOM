using MediatR;
using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Features.Expenses.Queries;

public class GetExpenseQuery : IRequest<ExpenseResponse>
{
    public Guid ExpenseId { get; set; }
    public Guid UserId { get; set; }
}
