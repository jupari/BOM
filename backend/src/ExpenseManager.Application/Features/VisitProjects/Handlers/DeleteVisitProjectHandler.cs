using MediatR;
using ExpenseManager.Application.Features.VisitProjects.Commands;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.VisitProjects.Handlers;

public class DeleteVisitProjectHandler : IRequestHandler<DeleteVisitProjectCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteVisitProjectHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteVisitProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _unitOfWork.VisitProjects.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new InvalidOperationException("Project not found");

        if (project.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Project not found");

        var visits = await _unitOfWork.Visits.GetByProjectIdAsync(request.Id, cancellationToken);
        if (visits.Count > 0)
            throw new InvalidOperationException("No se puede eliminar un proyecto con visitas asociadas. Archívelo en su lugar.");

        _unitOfWork.VisitProjects.Remove(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
