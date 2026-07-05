using MediatR;
using ExpenseManager.Application.DTOs.VisitProjects;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.VisitProjects.Queries;

public class GetVisitProjectsQuery : IRequest<VisitProjectListResponse>
{
    public Guid CompanyId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public VisitProjectStatus? Status { get; set; }
}
