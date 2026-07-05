using Microsoft.Extensions.Logging;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Services;

public class LocalFileStorageService : IStorageService
{
    private readonly string _storageRoot;
    private readonly string _publicBaseUrl;
    private readonly ILogger<LocalFileStorageService> _logger;

    public LocalFileStorageService(string storageRoot, string publicBaseUrl, ILogger<LocalFileStorageService> logger)
    {
        _storageRoot = storageRoot;
        _publicBaseUrl = publicBaseUrl.TrimEnd('/');
        _logger = logger;

        Directory.CreateDirectory(_storageRoot);
    }

    public async Task<string> UploadAsync(string fileName, byte[] fileContent, string contentType, CancellationToken cancellationToken = default)
    {
        var objectName = $"{Guid.NewGuid()}_{DateTime.UtcNow:yyyyMMddHHmmss}_{Path.GetFileName(fileName)}";
        var filePath = Path.Combine(_storageRoot, objectName);

        await File.WriteAllBytesAsync(filePath, fileContent, cancellationToken);

        var relativePath = $"/uploads/{objectName}";
        _logger.LogInformation("File uploaded successfully: {Path}", relativePath);
        return relativePath;
    }

    public Task DeleteAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        try
        {
            string objectName;
            if (fileUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                objectName = Path.GetFileName(new Uri(fileUrl).AbsolutePath);
            else
                objectName = Path.GetFileName(fileUrl);
            var filePath = Path.Combine(_storageRoot, objectName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                _logger.LogInformation("File deleted successfully: {Url}", fileUrl);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting local file: {FileUrl}", fileUrl);
        }

        return Task.CompletedTask;
    }
}
