using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IFieldSessionRepository
{
    Task<FieldSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<FieldSession?> GetOpenByAgentIdAsync(Guid agentId, CancellationToken cancellationToken = default);
    Task<List<FieldSession>> GetActiveByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default);
    void Add(FieldSession session);
    void Update(FieldSession session);
}
