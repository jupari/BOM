using MediatR;
using ExpenseManager.Application.DTOs.Visits;

namespace ExpenseManager.Application.Features.Visits.Queries;

public class GetLiveVisitsQuery : IRequest<List<VisitResponse>>
{
    public Guid CompanyId { get; set; }
}
