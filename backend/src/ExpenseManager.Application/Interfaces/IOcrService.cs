using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Interfaces;

public interface IOcrService
{
    bool IsAvailable { get; }

    Task<OcrExtractResponse> ExtractAsync(byte[] imageData, string contentType, OcrExtractContext context, CancellationToken cancellationToken = default);
}

/// <summary>Per-request context an OCR provider needs to ground its extraction (company's own categories, locale).</summary>
public sealed record OcrExtractContext(
    IReadOnlyList<OcrCategoryHint> Categories,
    string DefaultCurrency = "COP",
    string CountryHint = "CO");

public sealed record OcrCategoryHint(string Name, string Label);
