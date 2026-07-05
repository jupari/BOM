using MediatR;
using ExpenseManager.Application.DTOs.Visits;

namespace ExpenseManager.Application.Features.Visits.Commands;

public class CheckOutCommand : IRequest<VisitResponse>
{
    public Guid VisitId { get; set; }
    public Guid FieldAgentId { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? Notes { get; set; }
}
