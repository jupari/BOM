using MediatR;
using ExpenseManager.Application.DTOs.Customers;
using ExpenseManager.Application.Features.Customers.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Customers.Handlers;

public class GetCustomersHandler : IRequestHandler<GetCustomersQuery, CustomerListResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCustomersHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerListResponse> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _unitOfWork.Customers.GetByCompanyIdAsync(
            request.CompanyId,
            request.PageNumber,
            request.PageSize,
            request.IsActive,
            request.Zone,
            request.Name,
            request.DocumentNumber,
            request.Phone,
            request.AgentName,
            request.Type,
            cancellationToken);

        return new CustomerListResponse
        {
            Items = items.Select(c => CreateCustomerHandler.MapToResponse(c, null)).ToList(),
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
