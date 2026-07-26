using MediatR;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class CreateCustomerTypeCommandHandler : IRequestHandler<CreateCustomerTypeCommand, CustomerTypeResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerTypeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerTypeResponse> Handle(CreateCustomerTypeCommand request, CancellationToken cancellationToken)
    {
        var normalizedName = request.Name.Trim().ToUpperInvariant();

        var existing = await _unitOfWork.CustomerTypes.GetByNameAsync(request.CompanyId, normalizedName, cancellationToken);
        if (existing != null)
        {
            throw new InvalidOperationException($"Ya existe un tipo de cliente con el código '{normalizedName}'");
        }

        var customerType = new CustomerType
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            Name = normalizedName,
            Label = request.Label.Trim(),
            IsActive = true
        };

        _unitOfWork.CustomerTypes.Add(customerType);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CustomerTypeResponse
        {
            Id = customerType.Id,
            CompanyId = customerType.CompanyId,
            Name = customerType.Name,
            Label = customerType.Label,
            IsActive = customerType.IsActive,
            CreatedAt = customerType.CreatedAt,
            UpdatedAt = customerType.UpdatedAt
        };
    }
}
