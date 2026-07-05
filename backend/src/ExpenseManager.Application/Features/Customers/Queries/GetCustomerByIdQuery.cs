using MediatR;
using ExpenseManager.Application.DTOs.Customers;

namespace ExpenseManager.Application.Features.Customers.Queries;

public class GetCustomerByIdQuery : IRequest<CustomerResponse>
{
    public Guid CustomerId { get; set; }
    public Guid CompanyId { get; set; }
}
