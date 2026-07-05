using MediatR;
using ExpenseManager.Application.DTOs.Visits;
using ExpenseManager.Application.Features.Visits.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Visits.Handlers;

public class CheckOutHandler : IRequestHandler<CheckOutCommand, VisitResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFieldHubNotifier _notifier;

    public CheckOutHandler(IUnitOfWork unitOfWork, IFieldHubNotifier notifier)
    {
        _unitOfWork = unitOfWork;
        _notifier = notifier;
    }

    public async Task<VisitResponse> Handle(CheckOutCommand request, CancellationToken cancellationToken)
    {
        var visit = await _unitOfWork.Visits.GetByIdAsync(request.VisitId, cancellationToken)
            ?? throw new InvalidOperationException("Visit not found");

        if (visit.FieldAgentId != request.FieldAgentId)
            throw new InvalidOperationException("Visit not found");

        if (visit.Status != VisitStatus.InProgress)
            throw new InvalidOperationException("Visit is not in InProgress status");

        var evidence = await _unitOfWork.VisitEvidences.GetByVisitIdAsync(visit.Id, cancellationToken);
        if (evidence.Count == 0)
            throw new InvalidOperationException("Debes adjuntar al menos una evidencia antes de cerrar la visita");

        visit.Status = VisitStatus.Completed;
        visit.CheckOutAt = DateTime.UtcNow;
        visit.CheckOutLatitude = request.Latitude;
        visit.CheckOutLongitude = request.Longitude;
        if (request.Notes != null) visit.Notes = request.Notes;
        visit.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Visits.Update(visit);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _notifier.NotifyVisitCheckedOut(
            visit.CompanyId, visit.Id, visit.FieldAgentId,
            request.Latitude, request.Longitude, visit.CheckOutAt.Value, cancellationToken);

        return CreateVisitHandler.MapToResponse(
            visit,
            visit.Customer?.Name ?? string.Empty,
            visit.FieldAgent?.Name ?? string.Empty);
    }
}
