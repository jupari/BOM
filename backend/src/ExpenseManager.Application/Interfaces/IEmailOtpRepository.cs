using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IEmailOtpRepository
{
    void Add(EmailOtpCode otp);
    Task<EmailOtpCode?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    void Update(EmailOtpCode otp);
}
