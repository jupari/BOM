using MediatR;
using ExpenseManager.Application.DTOs.Location;

namespace ExpenseManager.Application.Features.Location.Queries;

public class GetLocationTrackQuery : IRequest<LocationTrackResponse>
{
    public Guid CompanyId { get; set; }
    public Guid AgentId { get; set; }
    public Guid? SessionId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}
