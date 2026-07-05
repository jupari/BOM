using MediatR;
using ExpenseManager.Application.DTOs.FieldSessions;

namespace ExpenseManager.Application.Features.FieldSessions.Commands;

public class EndFieldSessionCommand : IRequest<FieldSessionResponse>
{
    public Guid SessionId { get; set; }
    public Guid FieldAgentId { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
}
