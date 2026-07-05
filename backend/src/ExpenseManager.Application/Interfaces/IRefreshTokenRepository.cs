using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IRefreshTokenRepository
{
    void Add(RefreshToken token);
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
}
