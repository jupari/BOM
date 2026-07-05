using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class SurveyRepository : ISurveyRepository
{
    private readonly ExpenseManagerDbContext _context;
    public SurveyRepository(ExpenseManagerDbContext context) => _context = context;

    public async Task<Survey?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Surveys
            .Include(s => s.Questions)
            .Include(s => s.Responses)
            .Include(s => s.Assignments)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<(List<Survey> Items, int TotalCount)> GetByCompanyIdAsync(
        Guid companyId, bool? isActive = null, Guid? forUserId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Surveys
            .Include(s => s.Questions)
            .Include(s => s.Responses)
            .Include(s => s.Assignments)
            .Where(s => s.CompanyId == companyId);

        if (isActive.HasValue) query = query.Where(s => s.IsActive == isActive.Value);

        if (forUserId.HasValue)
        {
            var groupIds = await _context.UserGroupMembers
                .Where(m => m.UserId == forUserId.Value)
                .Select(m => m.UserGroupId)
                .ToListAsync(cancellationToken);

            query = query.Where(s => s.Assignments.Any(a =>
                a.UserId == forUserId.Value || (a.UserGroupId != null && groupIds.Contains(a.UserGroupId.Value))));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(s => s.CreatedAt).ToListAsync(cancellationToken);
        return (items, totalCount);
    }

    public async Task<List<Survey>> GetActiveByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _context.Surveys
            .Include(s => s.Questions)
            .Where(s => s.CompanyId == companyId && s.IsActive
                && (s.ValidFrom == null || s.ValidFrom <= now)
                && (s.ValidTo == null || s.ValidTo >= now))
            .OrderBy(s => s.Title)
            .ToListAsync(cancellationToken);
    }

    public void Add(Survey survey) => _context.Surveys.Add(survey);
    public void Update(Survey survey) => _context.Surveys.Update(survey);
}

public class SurveyResponseRepository : ISurveyResponseRepository
{
    private readonly ExpenseManagerDbContext _context;
    public SurveyResponseRepository(ExpenseManagerDbContext context) => _context = context;

    public async Task<List<SurveyResponse>> GetBySurveyIdAsync(Guid surveyId, CancellationToken cancellationToken = default)
    {
        return await _context.SurveyResponses
            .Include(r => r.Answers)
            .Where(r => r.SurveyId == surveyId)
            .ToListAsync(cancellationToken);
    }

    public async Task<SurveyResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.SurveyResponses
            .Include(r => r.Answers)
            .Include(r => r.Survey!).ThenInclude(s => s.Questions)
            .Include(r => r.FieldAgent)
            .Include(r => r.Customer)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public void Add(SurveyResponse response) => _context.SurveyResponses.Add(response);
}
