using MediatR;
using ExpenseManager.Application.DTOs.Visits;

namespace ExpenseManager.Application.Features.Visits.Commands;

public class CancelVisitCommand : IRequest<VisitResponse>
{
    public Guid VisitId { get; set; }
    public Guid CompanyId { get; set; }
}
