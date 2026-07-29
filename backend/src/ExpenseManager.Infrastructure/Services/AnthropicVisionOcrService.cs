using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Services;

/// <summary>
/// Extracts structured data from receipt/invoice photos using the Claude Messages API.
/// Talks to the API directly over HttpClient (no SDK dependency) using a forced tool-call
/// so the model's output is always well-formed JSON matching our schema.
/// </summary>
public class AnthropicVisionOcrService : IOcrService
{
    private const string ApiUrl = "https://api.anthropic.com/v1/messages";
    private const string AnthropicVersion = "2023-06-01";
    private const string ToolName = "record_receipt";

    private static readonly HashSet<string> SupportedMediaTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/gif", "image/webp"
    };

    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;
    private readonly ILogger<AnthropicVisionOcrService> _logger;

    public AnthropicVisionOcrService(HttpClient httpClient, string apiKey, string model, ILogger<AnthropicVisionOcrService> logger)
    {
        _httpClient = httpClient;
        _apiKey = apiKey;
        _model = model;
        _logger = logger;
    }

    public bool IsAvailable => true;

    public async Task<OcrExtractResponse> ExtractAsync(byte[] imageData, string contentType, OcrExtractContext context, CancellationToken cancellationToken = default)
    {
        var mediaType = SupportedMediaTypes.Contains(contentType) ? contentType : "image/jpeg";
        var requestBody = BuildRequestBody(imageData, mediaType, context);

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, ApiUrl)
        {
            Content = new StringContent(requestBody.ToJsonString(), Encoding.UTF8, "application/json")
        };
        httpRequest.Headers.Add("x-api-key", _apiKey);
        httpRequest.Headers.Add("anthropic-version", AnthropicVersion);

        // Transport/auth failures are allowed to throw — the handler translates
        // them into Available = false rather than a 500.
        using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Anthropic vision API returned {Status}: {Body}", response.StatusCode, errorBody);
            throw new InvalidOperationException($"Anthropic API error: {response.StatusCode}");
        }

        var raw = await response.Content.ReadAsStringAsync(cancellationToken);
        return ParseResponse(raw, context);
    }

    private JsonObject BuildRequestBody(byte[] imageData, string mediaType, OcrExtractContext context)
    {
        var categoryNames = context.Categories.Select(c => c.Name).ToList();
        var categoryList = string.Join(", ", context.Categories.Select(c => $"{c.Name} ({c.Label})"));

        var suggestedCategorySchema = categoryNames.Count > 0
            ? new JsonObject
            {
                ["type"] = new JsonArray("string", "null"),
                ["enum"] = new JsonArray(categoryNames.Select(n => (JsonNode)JsonValue.Create(n)).Append(null).ToArray()),
                ["description"] = "La categoría de gasto que mejor corresponde, elegida EXCLUSIVAMENTE de la lista dada, o null si ninguna aplica."
            }
            : NullableProp("string", "Categoría sugerida (no hay categorías configuradas para esta empresa).");

        var inputSchema = new JsonObject
        {
            ["type"] = "object",
            ["properties"] = new JsonObject
            {
                ["amount"] = NullableProp("number", "Valor total del comprobante, como número (sin símbolos ni separadores de miles)."),
                ["subtotal"] = NullableProp("number", "Valor antes de impuestos, si aparece por separado."),
                ["taxAmount"] = NullableProp("number", "IVA u otros impuestos, si aparecen por separado."),
                ["currency"] = NullableProp("string", "Código de moneda ISO de 3 letras (COP, USD, EUR). COP si no es claro."),
                ["expenseDate"] = NullableProp("string", "Fecha del comprobante en formato ISO 8601 (YYYY-MM-DD)."),
                ["merchant"] = NullableProp("string", "Nombre del comercio o emisor."),
                ["merchantTaxId"] = NullableProp("string", "NIT o identificación tributaria del emisor, si aparece."),
                ["invoiceNumber"] = NullableProp("string", "Número de factura o recibo, si aparece."),
                ["suggestedCategory"] = suggestedCategorySchema,
                ["overallConfidence"] = new JsonObject { ["type"] = "number", ["description"] = "Confianza global de 0 a 1 en la extracción completa." },
                ["fieldConfidence"] = new JsonObject
                {
                    ["type"] = "object",
                    ["description"] = "Confianza de 0 a 1 por cada campo extraído que tenga valor (ej: amount, expenseDate, merchant, taxAmount, suggestedCategory).",
                    ["additionalProperties"] = new JsonObject { ["type"] = "number" }
                }
            },
            ["required"] = new JsonArray("overallConfidence", "fieldConfidence")
        };

        var systemPrompt =
            "Eres un asistente que extrae datos estructurados de fotos de recibos y facturas de gastos " +
            "colombianos (recibos térmicos de gasolina, parqueaderos, restaurantes, tiendas de barrio, " +
            "facturas electrónicas DIAN). Formatos numéricos colombianos: el punto '.' separa miles y la " +
            "coma ',' separa decimales (ej: \"45.900\" son cuarenta y cinco mil novecientos pesos, no " +
            "cuarenta y cinco punto nueve). El IVA suele aparecer como \"IVA 19%\" o \"IVA\". El NIT tiene " +
            "formato dígitos-guion-dígito de verificación (ej: 900.123.456-7). Si la imagen no es un " +
            "comprobante o no puedes leer un campo con confianza razonable, déjalo nulo y refleja esa " +
            "incertidumbre en fieldConfidence en vez de inventar un valor. " +
            (categoryList.Length > 0
                ? $"Categorías de gasto disponibles para esta empresa: {categoryList}."
                : "No hay categorías de gasto configuradas para esta empresa; deja suggestedCategory en null.");

        var content = new JsonArray
        {
            new JsonObject
            {
                ["type"] = "image",
                ["source"] = new JsonObject
                {
                    ["type"] = "base64",
                    ["media_type"] = mediaType,
                    ["data"] = Convert.ToBase64String(imageData)
                }
            },
            new JsonObject
            {
                ["type"] = "text",
                ["text"] = "Extrae los datos de este comprobante de gasto."
            }
        };

        return new JsonObject
        {
            ["model"] = _model,
            ["max_tokens"] = 4096,
            ["system"] = new JsonArray
            {
                new JsonObject
                {
                    ["type"] = "text",
                    ["text"] = systemPrompt,
                    ["cache_control"] = new JsonObject { ["type"] = "ephemeral" }
                }
            },
            ["tools"] = new JsonArray
            {
                new JsonObject
                {
                    ["name"] = ToolName,
                    ["description"] = "Registra los datos extraídos de un comprobante de gasto.",
                    ["input_schema"] = inputSchema
                }
            },
            ["tool_choice"] = new JsonObject { ["type"] = "tool", ["name"] = ToolName },
            ["messages"] = new JsonArray
            {
                new JsonObject { ["role"] = "user", ["content"] = content }
            }
        };
    }

    private static JsonObject NullableProp(string type, string description) => new()
    {
        ["type"] = new JsonArray(type, "null"),
        ["description"] = description
    };

    private OcrExtractResponse ParseResponse(string raw, OcrExtractContext context)
    {
        // A content-level problem (refusal, malformed JSON, no tool call) must never
        // throw — it degrades to Available = true with nulls + Warning, so the app
        // falls through to the review screen with empty fields instead of erroring.
        try
        {
            using var doc = JsonDocument.Parse(raw);
            var root = doc.RootElement;

            var stopReason = root.TryGetProperty("stop_reason", out var srEl) ? srEl.GetString() : null;
            if (string.Equals(stopReason, "refusal", StringComparison.OrdinalIgnoreCase))
            {
                return Degraded("El modelo no pudo procesar esta imagen.");
            }

            if (!root.TryGetProperty("content", out var contentArray) || contentArray.ValueKind != JsonValueKind.Array)
            {
                return Degraded("Respuesta inesperada del servicio de escaneo.");
            }

            JsonElement? toolInput = null;
            foreach (var block in contentArray.EnumerateArray())
            {
                if (block.TryGetProperty("type", out var t) && t.GetString() == "tool_use" &&
                    block.TryGetProperty("name", out var n) && n.GetString() == ToolName &&
                    block.TryGetProperty("input", out var blockInput))
                {
                    toolInput = blockInput;
                    break;
                }
            }

            if (toolInput is null)
            {
                return Degraded("No se pudo extraer información del comprobante.");
            }

            var input = toolInput.Value;
            var result = new OcrExtractResponse
            {
                Available = true,
                Provider = "Claude",
                RawText = string.Empty,
                Amount = ReadDecimal(input, "amount"),
                Subtotal = ReadDecimal(input, "subtotal"),
                TaxAmount = ReadDecimal(input, "taxAmount"),
                Currency = ReadString(input, "currency") ?? context.DefaultCurrency,
                Merchant = ReadString(input, "merchant"),
                MerchantTaxId = ReadString(input, "merchantTaxId"),
                InvoiceNumber = ReadString(input, "invoiceNumber"),
                SuggestedCategory = ReadString(input, "suggestedCategory"),
                OverallConfidence = ReadDouble(input, "overallConfidence") ?? 0
            };

            var dateStr = ReadString(input, "expenseDate");
            if (!string.IsNullOrWhiteSpace(dateStr) &&
                DateTime.TryParse(dateStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
            {
                result.ExpenseDate = parsedDate;
            }

            if (input.TryGetProperty("fieldConfidence", out var fc) && fc.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in fc.EnumerateObject())
                {
                    if (prop.Value.ValueKind == JsonValueKind.Number && prop.Value.TryGetDouble(out var v))
                    {
                        result.FieldConfidence[prop.Name] = v;
                    }
                }
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to parse Anthropic vision response");
            return Degraded("No se pudo interpretar la respuesta del servicio de escaneo.");
        }
    }

    private static OcrExtractResponse Degraded(string warning) => new()
    {
        Available = true,
        Provider = "Claude",
        Warning = warning
    };

    private static decimal? ReadDecimal(JsonElement obj, string name) =>
        obj.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetDecimal(out var d) ? d : null;

    private static double? ReadDouble(JsonElement obj, string name) =>
        obj.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetDouble(out var d) ? d : null;

    private static string? ReadString(JsonElement obj, string name) =>
        obj.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}
