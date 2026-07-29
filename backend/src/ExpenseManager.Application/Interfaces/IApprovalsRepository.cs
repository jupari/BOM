using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IApprovalsRepository
{
    Task<Approval?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Approval>> GetByReportIdAsync(Guid reportId, CancellationToken cancellationToken = default);
    void Add(Approval approval);
    void Update(Approval approval);
}
