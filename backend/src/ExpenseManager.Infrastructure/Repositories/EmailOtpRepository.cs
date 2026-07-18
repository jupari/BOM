using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Infrastructure.Persistence;

namespace ExpenseManager.Infrastructure.Repositories;

public class EmailOtpRepository : IEmailOtpRepository
{
    private readonly ExpenseManagerDbContext _context;

    public EmailOtpRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public void Add(EmailOtpCode otp)
    {
        _context.EmailOtpCodes.Add(otp);
    }

    public async Task<EmailOtpCode?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.EmailOtpCodes
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public void Update(EmailOtpCode otp)
    {
        _context.EmailOtpCodes.Update(otp);
    }
}
