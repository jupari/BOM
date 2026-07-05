using MediatR;
using ExpenseManager.Application.DTOs.Customers;
using ExpenseManager.Application.Features.Customers.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Customers.Handlers;

public class GetCustomerByIdHandler : IRequestHandler<GetCustomerByIdQuery, CustomerResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCustomerByIdHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerResponse> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw new InvalidOperationException("Customer not found");

        if (customer.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Customer not found");

        return CreateCustomerHandler.MapToResponse(customer, null);
    }
}
