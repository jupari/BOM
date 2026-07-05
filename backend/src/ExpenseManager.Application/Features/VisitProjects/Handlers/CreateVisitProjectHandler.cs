using MediatR;
using ExpenseManager.Application.DTOs.VisitProjects;
using ExpenseManager.Application.Features.VisitProjects.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.VisitProjects.Handlers;

public class CreateVisitProjectHandler : IRequestHandler<CreateVisitProjectCommand, VisitProjectResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateVisitProjectHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<VisitProjectResponse> Handle(CreateVisitProjectCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new InvalidOperationException("El nombre del proyecto es requerido");

        var createdBy = await _unitOfWork.Users.GetByIdAsync(request.CreatedByUserId, cancellationToken)
            ?? throw new InvalidOperationException("User not found");

        var project = new VisitProject
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            Name = request.Name.Trim(),
            Description = request.Description,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = VisitProjectStatus.Active,
            CreatedByUserId = request.CreatedByUserId,
            CreatedAt = DateTime.UtcNow
        };

        _unitOfWork.VisitProjects.Add(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponse(project, createdBy.Name);
    }

    internal static VisitProjectResponse MapToResponse(VisitProject project, string createdByName) => new()
    {
        Id = project.Id,
        Name = project.Name,
        Description = project.Description,
        StartDate = project.StartDate,
        EndDate = project.EndDate,
        Status = project.Status.ToString(),
        CreatedByUserId = project.CreatedByUserId,
        CreatedByUserName = createdByName,
        CreatedAt = project.CreatedAt,
        UpdatedAt = project.UpdatedAt
    };
}
