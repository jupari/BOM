using MediatR;
using ExpenseManager.Application.DTOs.Customers;
using ExpenseManager.Application.Features.Customers;
using ExpenseManager.Application.Features.Customers.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Customers.Handlers;

public class CreateCustomerHandler : IRequestHandler<CreateCustomerCommand, CustomerResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerResponse> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        CustomerFieldValidator.ValidateName(request.Name);
        CustomerFieldValidator.ValidateDocumentNumber(request.DocumentNumber);
        CustomerFieldValidator.ValidatePhone(request.Phone);
        CustomerFieldValidator.ValidateEmail(request.ContactEmail);
        CustomerFieldValidator.ValidateAddress(request.Address);

        var customerType = await _unitOfWork.CustomerTypes.GetByNameAsync(request.CompanyId, request.Type, cancellationToken)
            ?? throw new InvalidOperationException($"El tipo de cliente '{request.Type}' no existe");

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            DocumentNumber = request.DocumentNumber,
            Address = request.Address,
            Phone = request.Phone,
            ContactEmail = request.ContactEmail,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Zone = request.Zone,
            Type = customerType.Name,
            CompanyId = request.CompanyId,
            AssignedAgentId = request.AssignedAgentId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _unitOfWork.Customers.Add(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponse(customer, null);
    }

    internal static CustomerResponse MapToResponse(Customer customer, string? agentName) => new()
    {
        Id = customer.Id,
        Name = customer.Name,
        DocumentNumber = customer.DocumentNumber,
        Address = customer.Address,
        Phone = customer.Phone,
        ContactEmail = customer.ContactEmail,
        Latitude = customer.Latitude,
        Longitude = customer.Longitude,
        Zone = customer.Zone,
        Type = customer.Type,
        CompanyId = customer.CompanyId,
        AssignedAgentId = customer.AssignedAgentId,
        AssignedAgentName = agentName ?? customer.AssignedAgent?.Name,
        IsActive = customer.IsActive,
        CreatedAt = customer.CreatedAt,
        UpdatedAt = customer.UpdatedAt
    };
}
