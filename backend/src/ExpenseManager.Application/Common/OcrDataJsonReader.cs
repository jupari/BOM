using System.Text.Json;

namespace ExpenseManager.Application.Common;

/// <summary>
/// Reads the merchant/tax display fields out of Expense.OcrDataJson without promoting them
/// to real columns. See the mobile AddExpenseCubit for the JSON shape this expects
/// (`fields.merchant.value`, `fields.taxAmount.value`). Never throws — a malformed or absent
/// blob just means nothing to show, not a broken response.
/// </summary>
public static class OcrDataJsonReader
{
    public static (string? Merchant, decimal? TaxAmount) ReadMerchantAndTax(string? ocrDataJson)
    {
        if (string.IsNullOrWhiteSpace(ocrDataJson)) return (null, null);

        try
        {
            using var doc = JsonDocument.Parse(ocrDataJson);
            if (!doc.RootElement.TryGetProperty("fields", out var fields) || fields.ValueKind != JsonValueKind.Object)
            {
                return (null, null);
            }

            string? merchant = null;
            decimal? taxAmount = null;

            if (fields.TryGetProperty("merchant", out var merchantField) &&
                merchantField.TryGetProperty("value", out var merchantValue) &&
                merchantValue.ValueKind == JsonValueKind.String)
            {
                merchant = merchantValue.GetString();
            }

            if (fields.TryGetProperty("taxAmount", out var taxField) &&
                taxField.TryGetProperty("value", out var taxValue) &&
                taxValue.ValueKind == JsonValueKind.Number && taxValue.TryGetDecimal(out var parsedTax))
            {
                taxAmount = parsedTax;
            }

            return (merchant, taxAmount);
        }
        catch (JsonException)
        {
            return (null, null);
        }
    }
}
