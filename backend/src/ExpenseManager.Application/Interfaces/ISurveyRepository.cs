using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface ISurveyRepository
{
    Task<Survey?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(List<Survey> Items, int TotalCount)> GetByCompanyIdAsync(Guid companyId, bool? isActive = null, Guid? forUserId = null, CancellationToken cancellationToken = default);
    Task<List<Survey>> GetActiveByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default);
    void Add(Survey survey);
    void Update(Survey survey);
}

public interface ISurveyResponseRepository
{
    Task<List<SurveyResponse>> GetBySurveyIdAsync(Guid surveyId, CancellationToken cancellationToken = default);
    Task<SurveyResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    void Add(SurveyResponse response);
}
