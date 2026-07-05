using MediatR;

namespace ExpenseManager.Application.Features.VisitProjects.Commands;

public class DeleteVisitProjectCommand : IRequest<Unit>
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
}
