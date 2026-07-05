namespace ExpenseManager.Application.Interfaces;

public interface ISurveyPdfService
{
    Task<byte[]> GenerateResponsePdfAsync(Guid responseId, Guid companyId, CancellationToken cancellationToken = default);
}
