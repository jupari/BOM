using MediatR;
using ExpenseManager.Application.DTOs.FieldSessions;

namespace ExpenseManager.Application.Features.FieldSessions.Queries;

public class GetMyFieldSessionQuery : IRequest<FieldSessionResponse?>
{
    public Guid FieldAgentId { get; set; }
}
