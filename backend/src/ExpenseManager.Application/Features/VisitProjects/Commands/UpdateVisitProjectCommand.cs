using MediatR;
using ExpenseManager.Application.DTOs.VisitProjects;

namespace ExpenseManager.Application.Features.VisitProjects.Commands;

public class UpdateVisitProjectCommand : IRequest<VisitProjectResponse>
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
