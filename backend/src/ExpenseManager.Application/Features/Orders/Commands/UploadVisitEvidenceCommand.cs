using MediatR;
using ExpenseManager.Application.DTOs.Orders;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Orders.Commands;

public class UploadVisitEvidenceCommand : IRequest<VisitEvidenceResponse>
{
    public Guid VisitId { get; set; }
    public Guid FieldAgentId { get; set; }
    public EvidenceType Type { get; set; } = EvidenceType.Photo;
    public Stream FileStream { get; set; } = Stream.Null;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
}
