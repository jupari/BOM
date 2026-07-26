using MediatR;
using ExpenseManager.Application.DTOs.Admin;

namespace ExpenseManager.Application.Features.Admin.Queries;

public class GetCustomerTypesQuery : IRequest<List<CustomerTypeResponse>>
{
    public Guid CompanyId { get; set; }
}
