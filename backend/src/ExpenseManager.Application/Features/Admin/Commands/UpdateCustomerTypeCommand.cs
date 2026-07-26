using MediatR;
using ExpenseManager.Application.DTOs.Admin;

namespace ExpenseManager.Application.Features.Admin.Commands;

public class UpdateCustomerTypeCommand : IRequest<CustomerTypeResponse>
{
    public Guid CustomerTypeId { get; set; }
    public Guid CompanyId { get; set; }
    public string Label { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
