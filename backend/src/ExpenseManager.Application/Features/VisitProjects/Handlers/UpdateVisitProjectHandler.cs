using MediatR;
using ExpenseManager.Application.DTOs.VisitProjects;
using ExpenseManager.Application.Features.VisitProjects.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.VisitProjects.Handlers;

public class UpdateVisitProjectHandler : IRequestHandler<UpdateVisitProjectCommand, VisitProjectResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateVisitProjectHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<VisitProjectResponse> Handle(UpdateVisitProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _unitOfWork.VisitProjects.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new InvalidOperationException("Project not found");

        if (project.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Project not found");

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new InvalidOperationException("El nombre del proyecto es requerido");

        if (!Enum.TryParse<VisitProjectStatus>(request.Status, out var status))
            throw new InvalidOperationException("Invalid status");

        project.Name = request.Name.Trim();
        project.Description = request.Description;
        project.StartDate = request.StartDate;
        project.EndDate = request.EndDate;
        project.Status = status;
        project.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.VisitProjects.Update(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CreateVisitProjectHandler.MapToResponse(project, project.CreatedByUser?.Name ?? string.Empty);
    }
}
