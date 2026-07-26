using MediatR;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class UpdateCustomerTypeCommandHandler : IRequestHandler<UpdateCustomerTypeCommand, CustomerTypeResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCustomerTypeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerTypeResponse> Handle(UpdateCustomerTypeCommand request, CancellationToken cancellationToken)
    {
        var customerType = await _unitOfWork.CustomerTypes.GetByIdAsync(request.CustomerTypeId, cancellationToken)
            ?? throw new InvalidOperationException("Tipo de cliente no encontrado");

        if (customerType.CompanyId != request.CompanyId)
        {
            throw new InvalidOperationException("No tiene permisos para modificar este tipo de cliente");
        }

        customerType.Label = request.Label.Trim();
        customerType.IsActive = request.IsActive;
        customerType.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.CustomerTypes.Update(customerType);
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
