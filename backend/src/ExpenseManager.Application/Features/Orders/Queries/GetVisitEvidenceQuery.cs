using MediatR;
using ExpenseManager.Application.DTOs.Orders;

namespace ExpenseManager.Application.Features.Orders.Queries;

public class GetVisitEvidenceQuery : IRequest<List<VisitEvidenceResponse>>
{
    public Guid VisitId { get; set; }
    public Guid CompanyId { get; set; }
}
