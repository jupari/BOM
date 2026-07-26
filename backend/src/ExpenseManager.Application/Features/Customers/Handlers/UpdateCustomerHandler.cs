using MediatR;
using ExpenseManager.Application.DTOs.Customers;
using ExpenseManager.Application.Features.Customers;
using ExpenseManager.Application.Features.Customers.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Customers.Handlers;

public class UpdateCustomerHandler : IRequestHandler<UpdateCustomerCommand, CustomerResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCustomerHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerResponse> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw new InvalidOperationException("Customer not found");

        if (customer.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Customer not found");

        CustomerFieldValidator.ValidateName(request.Name);
        CustomerFieldValidator.ValidateDocumentNumber(request.DocumentNumber);
        CustomerFieldValidator.ValidatePhone(request.Phone);
        CustomerFieldValidator.ValidateEmail(request.ContactEmail);
        CustomerFieldValidator.ValidateAddress(request.Address);

        var customerType = await _unitOfWork.CustomerTypes.GetByNameAsync(request.CompanyId, request.Type, cancellationToken)
            ?? throw new InvalidOperationException($"El tipo de cliente '{request.Type}' no existe");

        customer.Name = request.Name;
        customer.DocumentNumber = request.DocumentNumber;
        customer.Address = request.Address;
        customer.Phone = request.Phone;
        customer.ContactEmail = request.ContactEmail;
        customer.Latitude = request.Latitude;
        customer.Longitude = request.Longitude;
        customer.Zone = request.Zone;
        customer.Type = customerType.Name;
        customer.AssignedAgentId = request.AssignedAgentId;
        customer.IsActive = request.IsActive;
        customer.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Customers.Update(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CreateCustomerHandler.MapToResponse(customer, null);
    }
}
