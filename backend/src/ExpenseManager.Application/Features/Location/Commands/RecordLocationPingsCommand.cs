using MediatR;
using ExpenseManager.Application.DTOs.Location;

namespace ExpenseManager.Application.Features.Location.Commands;

public class RecordLocationPingsCommand : IRequest<Unit>
{
    public Guid CompanyId { get; set; }
    public Guid FieldAgentId { get; set; }
    public Guid FieldSessionId { get; set; }
    public List<LocationPingItem> Pings { get; set; } = new();
}
