using Google.Cloud.Vision.V1;
using Microsoft.Extensions.Logging;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;
using System.Text.RegularExpressions;

namespace ExpenseManager.Infrastructure.Services;

public class GoogleCloudVisionService : IOcrService
{
    private readonly ImageAnnotatorClient _visionClient;
    private readonly ILogger<GoogleCloudVisionService> _logger;

    public GoogleCloudVisionService(ILogger<GoogleCloudVisionService> logger)
    {
        _logger = logger;

        try
        {
            _visionClient = ImageAnnotatorClient.Create();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize Google Cloud Vision client");
            throw;
        }
    }

    public bool IsAvailable => true;

    public async Task<OcrExtractResponse> ExtractAsync(byte[] imageData, string contentType, OcrExtractContext context, CancellationToken cancellationToken = default)
    {
        var image = Image.FromBytes(imageData);
        var request = new AnnotateImageRequest
        {
            Image = image,
            Features = { new Feature { Type = Feature.Types.Type.DocumentTextDetection } }
        };

        var batchRequest = new BatchAnnotateImagesRequest { Requests = { request } };
        var response = await _visionClient.BatchAnnotateImagesAsync(batchRequest);
        var annotation = response.Responses[0];

        if (annotation.Error != null)
        {
            throw new InvalidOperationException($"Vision API error: {annotation.Error.Message}");
        }

        var fullText = annotation.FullTextAnnotation?.Text ?? string.Empty;
        var extractedData = ExtractDataFromText(fullText);
        extractedData.Provider = "GoogleVision";
        extractedData.Currency = context.DefaultCurrency;

        return extractedData;
    }

    private OcrExtractResponse ExtractDataFromText(string text)
    {
        var response = new OcrExtractResponse { RawText = text };

        if (string.IsNullOrWhiteSpace(text))
            return response;

        ExtractAmount(text, response);
        ExtractDate(text, response);
        ExtractMerchant(text, response);

        return response;
    }

    private void ExtractAmount(string text, OcrExtractResponse response)
    {
        var amountPatterns = new[]
        {
            @"(?:total|amount|suma|subtotal|neto)\s*:?\s*(\$?\d+[.,]\d{2})",
            @"(\$?\d+[.,]\d{2})\s*(?:cop|usd|eur)",
            @"(\d+[.,]\d{2})\s*(?:pesos|dólares|euros)",
            @"(?:^\s*)?(\$?\d+[.,]\d{2})(?:\s*$)"
        };

        foreach (var pattern in amountPatterns)
        {
            var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase | RegexOptions.Multiline);
            if (match.Success)
            {
                var amountStr = match.Groups[1].Value.Replace("$", "").Replace(".", "").Replace(",", ".");
                if (decimal.TryParse(amountStr, out var amount))
                {
                    response.Amount = amount;
                    break;
                }
            }
        }
    }

    private void ExtractDate(string text, OcrExtractResponse response)
    {
        var datePatterns = new[]
        {
            @"(\d{1,2})[/-](\d{1,2})[/-](\d{2,4})",
            @"(\d{4})[/-](\d{1,2})[/-](\d{1,2})",
            @"(?:enero|febrero|marzo|abril|mayo|junio|julio|agosto|septiembre|octubre|noviembre|diciembre|jan|feb|mar|apr|may|jun|jul|aug|sep|oct|nov|dec)\s*\d{1,2},?\s*\d{4}"
        };

        foreach (var pattern in datePatterns)
        {
            var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);
            if (match.Success)
            {
                try
                {
                    if (DateTime.TryParse(match.Value, out var date))
                    {
                        if (date > DateTime.UtcNow) date = date.AddYears(-1);
                        response.ExpenseDate = date;
                        break;
                    }
                }
                catch { }
            }
        }
    }

    private void ExtractMerchant(string text, OcrExtractResponse response)
    {
        var lines = text.Split(new[] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in lines.Take(3))
        {
            var trimmed = line.Trim();
            if (trimmed.Length > 3 && trimmed.Length < 100 && !Regex.IsMatch(trimmed, @"^\d+"))
            {
                response.Merchant = trimmed;
                break;
            }
        }
    }
}
