using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class VisitEvidenceRepository : IVisitEvidenceRepository
{
    private readonly ExpenseManagerDbContext _context;

    public VisitEvidenceRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<List<VisitEvidence>> GetByVisitIdAsync(Guid visitId, CancellationToken cancellationToken = default)
    {
        return await _context.VisitEvidences
            .Include(e => e.FieldAgent)
            .Where(e => e.VisitId == visitId)
            .OrderBy(e => e.CapturedAt)
            .ToListAsync(cancellationToken);
    }

    public void Add(VisitEvidence evidence) => _context.VisitEvidences.Add(evidence);
}
