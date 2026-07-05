using MediatR;
using ExpenseManager.Application.Features.Customers.Commands;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Customers.Handlers;

public class DeleteCustomerHandler : IRequestHandler<DeleteCustomerCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCustomerHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw new InvalidOperationException("Customer not found");

        if (customer.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Customer not found");

        _unitOfWork.Customers.Remove(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
