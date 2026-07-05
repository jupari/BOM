using MediatR;
using ExpenseManager.Application.DTOs.Orders;
using ExpenseManager.Application.Features.Orders.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Orders.Handlers;

public class GetVisitEvidenceHandler : IRequestHandler<GetVisitEvidenceQuery, List<VisitEvidenceResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReceiptUrlResolver _urlResolver;

    public GetVisitEvidenceHandler(IUnitOfWork unitOfWork, IReceiptUrlResolver urlResolver)
    {
        _unitOfWork = unitOfWork;
        _urlResolver = urlResolver;
    }

    public async Task<List<VisitEvidenceResponse>> Handle(GetVisitEvidenceQuery request, CancellationToken cancellationToken)
    {
        var visit = await _unitOfWork.Visits.GetByIdAsync(request.VisitId, cancellationToken)
            ?? throw new InvalidOperationException("Visit not found");

        if (visit.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Visit not found");

        var evidences = await _unitOfWork.VisitEvidences.GetByVisitIdAsync(request.VisitId, cancellationToken);
        return evidences.Select(e => UploadVisitEvidenceHandler.MapToResponse(
            e, e.FieldAgent?.Name ?? string.Empty, _urlResolver)).ToList();
    }
}
