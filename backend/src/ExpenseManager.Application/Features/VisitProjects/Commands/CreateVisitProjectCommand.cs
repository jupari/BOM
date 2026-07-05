using MediatR;
using ExpenseManager.Application.DTOs.VisitProjects;

namespace ExpenseManager.Application.Features.VisitProjects.Commands;

public class CreateVisitProjectCommand : IRequest<VisitProjectResponse>
{
    public Guid CompanyId { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
