using MediatR;
using ExpenseManager.Application.DTOs.Visits;
using ExpenseManager.Application.Features.Visits.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Visits.Handlers;

public class CancelVisitHandler : IRequestHandler<CancelVisitCommand, VisitResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public CancelVisitHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<VisitResponse> Handle(CancelVisitCommand request, CancellationToken cancellationToken)
    {
        var visit = await _unitOfWork.Visits.GetByIdAsync(request.VisitId, cancellationToken)
            ?? throw new InvalidOperationException("Visit not found");

        if (visit.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Visit not found");

        if (visit.Status is VisitStatus.Completed or VisitStatus.Cancelled)
            throw new InvalidOperationException("La visita ya está finalizada");

        visit.Status = VisitStatus.Cancelled;
        visit.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Visits.Update(visit);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CreateVisitHandler.MapToResponse(
            visit, visit.Customer?.Name ?? string.Empty, visit.FieldAgent?.Name ?? string.Empty);
    }
}
