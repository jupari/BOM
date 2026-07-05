using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IVisitRepository
{
    Task<Visit?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(List<Visit> Items, int TotalCount)> GetByCompanyIdAsync(Guid companyId, int pageNumber, int pageSize, Guid? agentId = null, Guid? customerId = null, VisitStatus? status = null, Guid? projectId = null, CancellationToken cancellationToken = default);
    Task<List<Visit>> GetLiveByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<List<Visit>> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<List<Visit>> GetForComplianceAsync(Guid companyId, Guid? agentId, Guid? projectId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default);
    void Add(Visit visit);
    void AddRange(IEnumerable<Visit> visits);
    void Update(Visit visit);
}
