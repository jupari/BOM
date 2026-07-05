using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IVisitEvidenceRepository
{
    Task<List<VisitEvidence>> GetByVisitIdAsync(Guid visitId, CancellationToken cancellationToken = default);
    void Add(VisitEvidence evidence);
}
