using System.Text.Json;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ExpenseManager.Infrastructure.Services;

public class SurveyPdfService : ISurveyPdfService
{
    private static readonly HashSet<QuestionType> ImageAnswerTypes = new()
    {
        QuestionType.PhotoCapture,
        QuestionType.Signature
    };

    private readonly IUnitOfWork _unitOfWork;
    private readonly IHttpClientFactory _httpClientFactory;

    public SurveyPdfService(IUnitOfWork unitOfWork, IHttpClientFactory httpClientFactory)
    {
        _unitOfWork = unitOfWork;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<byte[]> GenerateResponsePdfAsync(Guid responseId, Guid companyId, CancellationToken cancellationToken = default)
    {
        var response = await _unitOfWork.SurveyResponses.GetByIdAsync(responseId, cancellationToken)
            ?? throw new InvalidOperationException("Response not found");
        if (response.CompanyId != companyId)
            throw new InvalidOperationException("Response not found");

        var survey = response.Survey ?? throw new InvalidOperationException("Survey not found");
        var questionsById = survey.Questions.ToDictionary(q => q.Id);

        var imageUrls = response.Answers
            .Where(a => questionsById.TryGetValue(a.QuestionId, out var q) && ImageAnswerTypes.Contains(q.Type))
            .SelectMany(a => ParseValues(a.Value))
            .Distinct()
            .ToList();

        var imageBytes = new Dictionary<string, byte[]>();
        if (imageUrls.Count > 0)
        {
            var httpClient = _httpClientFactory.CreateClient();
            foreach (var url in imageUrls)
            {
                try
                {
                    imageBytes[url] = await httpClient.GetByteArrayAsync(url, cancellationToken);
                }
                catch
                {
                    // Image unavailable — the PDF will show a placeholder line instead.
                }
            }
        }

        var orderedAnswers = response.Answers
            .Where(a => questionsById.ContainsKey(a.QuestionId))
            .OrderBy(a => questionsById[a.QuestionId].Order)
            .ToList();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header().Column(col =>
                {
                    col.Item().Text(survey.Title).FontSize(18).Bold();
                    if (!string.IsNullOrEmpty(survey.Description))
                        col.Item().Text(survey.Description).FontSize(10).FontColor(Colors.Grey.Darken1);
                    col.Item().PaddingTop(5).Text($"Respondido: {response.RespondedAt:dd/MM/yyyy HH:mm}").FontSize(9);
                });

                page.Content().PaddingTop(10).Column(col =>
                {
                    foreach (var answer in orderedAnswers)
                    {
                        var question = questionsById[answer.QuestionId];

                        col.Item().PaddingBottom(10).Column(qCol =>
                        {
                            qCol.Item().Text(question.Text).Bold();

                            if (ImageAnswerTypes.Contains(question.Type))
                            {
                                var urls = ParseValues(answer.Value);
                                if (urls.Count == 0)
                                {
                                    qCol.Item().Text("(sin respuesta)").FontColor(Colors.Grey.Medium);
                                }
                                foreach (var url in urls)
                                {
                                    if (imageBytes.TryGetValue(url, out var bytes))
                                        qCol.Item().MaxHeight(200).Image(bytes).FitArea();
                                    else
                                        qCol.Item().Text($"[Imagen no disponible: {url}]").FontColor(Colors.Grey.Medium);
                                }
                            }
                            else if (question.Type == QuestionType.VideoCapture)
                            {
                                var urls = ParseValues(answer.Value);
                                qCol.Item().Text(urls.Count > 0 ? $"Video adjunto: {urls[0]}" : "(sin respuesta)");
                            }
                            else
                            {
                                qCol.Item().Text(string.IsNullOrEmpty(answer.Value) ? "(sin respuesta)" : answer.Value);
                            }
                        });
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.CurrentPageNumber();
                    x.Span(" / ");
                    x.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }

    private static List<string> ParseValues(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return new List<string>();
        try
        {
            var list = JsonSerializer.Deserialize<List<string>>(value);
            if (list != null) return list;
        }
        catch (JsonException)
        {
            // Not a JSON array — fall through and treat the raw value as a single URL.
        }
        return new List<string> { value };
    }
}
