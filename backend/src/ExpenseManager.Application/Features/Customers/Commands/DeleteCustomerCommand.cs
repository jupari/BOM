using MediatR;

namespace ExpenseManager.Application.Features.Customers.Commands;

public class DeleteCustomerCommand : IRequest
{
    public Guid CustomerId { get; set; }
    public Guid CompanyId { get; set; }
}
