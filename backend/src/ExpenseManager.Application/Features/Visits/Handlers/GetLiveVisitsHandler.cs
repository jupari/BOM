using MediatR;
using ExpenseManager.Application.DTOs.Visits;
using ExpenseManager.Application.Features.Visits.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Visits.Handlers;

public class GetLiveVisitsHandler : IRequestHandler<GetLiveVisitsQuery, List<VisitResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetLiveVisitsHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<VisitResponse>> Handle(GetLiveVisitsQuery request, CancellationToken cancellationToken)
    {
        var visits = await _unitOfWork.Visits.GetLiveByCompanyIdAsync(request.CompanyId, cancellationToken);
        return visits.Select(v => CreateVisitHandler.MapToResponse(
            v, v.Customer?.Name ?? string.Empty, v.FieldAgent?.Name ?? string.Empty)).ToList();
    }
}
