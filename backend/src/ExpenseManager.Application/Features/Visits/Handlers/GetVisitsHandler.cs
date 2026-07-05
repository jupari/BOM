using MediatR;
using ExpenseManager.Application.DTOs.Visits;
using ExpenseManager.Application.Features.Visits.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Visits.Handlers;

public class GetVisitsHandler : IRequestHandler<GetVisitsQuery, VisitListResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetVisitsHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<VisitListResponse> Handle(GetVisitsQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _unitOfWork.Visits.GetByCompanyIdAsync(
            request.CompanyId, request.PageNumber, request.PageSize,
            request.AgentId, request.CustomerId, request.Status, request.ProjectId, cancellationToken);

        return new VisitListResponse
        {
            Items = items.Select(v => CreateVisitHandler.MapToResponse(
                v, v.Customer?.Name ?? string.Empty, v.FieldAgent?.Name ?? string.Empty)).ToList(),
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
