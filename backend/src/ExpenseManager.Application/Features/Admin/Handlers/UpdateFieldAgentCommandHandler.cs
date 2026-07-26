using MediatR;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Common;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class UpdateFieldAgentCommandHandler : IRequestHandler<UpdateFieldAgentCommand, FieldAgentResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFieldAgentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<FieldAgentResponse> Handle(UpdateFieldAgentCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new InvalidOperationException("Vendedor no encontrado");

        if (user.CompanyId != request.CompanyId || user.Role != UserRole.FieldAgent)
        {
            throw new InvalidOperationException("Vendedor no encontrado");
        }

        PersonFieldValidator.ValidateName(request.Name, "El nombre");
        PersonFieldValidator.ValidatePhone(request.Phone);

        user.Name = request.Name;
        user.Phone = request.Phone;
        user.Zone = request.Zone;
        user.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CreateFieldAgentCommandHandler.MapToResponse(user);
    }
}
