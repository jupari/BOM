using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IVisitProjectRepository
{
    Task<VisitProject?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(List<VisitProject> Items, int TotalCount)> GetByCompanyIdAsync(Guid companyId, int pageNumber, int pageSize, VisitProjectStatus? status = null, CancellationToken cancellationToken = default);
    void Add(VisitProject project);
    void Update(VisitProject project);
    void Remove(VisitProject project);
}
