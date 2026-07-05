using Microsoft.AspNetCore.Http;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Services;

public class ReceiptUrlResolver : IReceiptUrlResolver
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ReceiptUrlResolver(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? Resolve(string? storedPath)
    {
        if (string.IsNullOrEmpty(storedPath)) return null;
        // Already absolute (GCS URLs or old records stored with full IP URL)
        if (storedPath.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return storedPath;
        // Relative path — build absolute URL from the current request host
        var request = _httpContextAccessor.HttpContext?.Request;
        if (request == null) return storedPath;
        return $"{request.Scheme}://{request.Host}{storedPath}";
    }
}
