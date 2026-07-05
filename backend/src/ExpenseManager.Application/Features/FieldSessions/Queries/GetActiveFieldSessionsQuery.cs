using MediatR;
using ExpenseManager.Application.DTOs.FieldSessions;

namespace ExpenseManager.Application.Features.FieldSessions.Queries;

public class GetActiveFieldSessionsQuery : IRequest<List<FieldSessionResponse>>
{
    public Guid CompanyId { get; set; }
}
