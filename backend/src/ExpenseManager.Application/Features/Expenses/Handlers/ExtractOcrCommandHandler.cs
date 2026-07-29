using MediatR;
using Microsoft.Extensions.Logging;
using ExpenseManager.Application.Features.Expenses.Commands;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Expenses.Handlers;

public class ExtractOcrCommandHandler : IRequestHandler<ExtractOcrCommand, OcrExtractResponse>
{
    private static readonly HashSet<string> SupportedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp", "image/gif"
    };

    private readonly IOcrService _ocrService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ExtractOcrCommandHandler> _logger;

    public ExtractOcrCommandHandler(IOcrService ocrService, IUnitOfWork unitOfWork, ILogger<ExtractOcrCommandHandler> logger)
    {
        _ocrService = ocrService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<OcrExtractResponse> Handle(ExtractOcrCommand request, CancellationToken cancellationToken)
    {
        if (request.ImageData == null || request.ImageData.Length == 0)
        {
            throw new InvalidOperationException("Image data is required");
        }

        const int maxFileSize = 20 * 1024 * 1024;
        if (request.ImageData.Length > maxFileSize)
        {
            throw new InvalidOperationException("Image size exceeds 20MB limit");
        }

        if (!SupportedContentTypes.Contains(request.ContentType))
        {
            throw new InvalidOperationException($"Unsupported image type: {request.ContentType}");
        }

        if (!_ocrService.IsAvailable)
        {
            return Unavailable();
        }

        var categories = await _unitOfWork.ExpenseCategories.GetByCompanyIdAsync(request.CompanyId, cancellationToken);
        var categoryHints = categories
            .Where(c => c.IsActive)
            .Select(c => new OcrCategoryHint(c.Name, c.Label))
            .ToList();

        var context = new OcrExtractContext(categoryHints);

        OcrExtractResponse result;
        try
        {
            result = await _ocrService.ExtractAsync(request.ImageData, request.ContentType, context, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Transport/auth failures degrade to "unavailable" rather than a 500 —
            // the client always has a manual fallback to fall through to.
            _logger.LogError(ex, "OCR provider failed for company {CompanyId}", request.CompanyId);
            return Unavailable();
        }

        // Never trust a category the model invented — structurally possible even
        // with an enum-constrained schema if the provider ignores it.
        if (result.SuggestedCategory != null && !categoryHints.Any(c => c.Name == result.SuggestedCategory))
        {
            result.SuggestedCategory = null;
        }

        ClampExpenseDate(result);

        if (result.RawText.Length > 4000)
        {
            result.RawText = result.RawText[..4000];
        }

        return result;
    }

    private static void ClampExpenseDate(OcrExtractResponse result)
    {
        if (!result.ExpenseDate.HasValue) return;

        var date = result.ExpenseDate.Value;
        if (date.Year < 2020)
        {
            result.ExpenseDate = null;
        }
        else if (date > DateTime.UtcNow)
        {
            result.ExpenseDate = DateTime.UtcNow;
        }
    }

    private static OcrExtractResponse Unavailable() => new()
    {
        Available = false,
        Provider = "None",
        Warning = "El escaneo automático no está disponible en este momento; ingresa los datos manualmente."
    };
}
