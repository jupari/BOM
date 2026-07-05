using Google.Cloud.Storage.V1;
using Microsoft.Extensions.Logging;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Services;

public class GoogleCloudStorageService : IStorageService
{
    private readonly StorageClient _storageClient;
    private readonly string _bucketName;
    private readonly ILogger<GoogleCloudStorageService> _logger;

    public GoogleCloudStorageService(string projectId, string bucketName, ILogger<GoogleCloudStorageService> logger)
    {
        _bucketName = bucketName;
        _logger = logger;

        if (string.IsNullOrEmpty(projectId) || string.IsNullOrEmpty(bucketName))
        {
            throw new ArgumentException("Project ID and bucket name must be provided");
        }

        try
        {
            _storageClient = StorageClient.Create();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize Google Cloud Storage client");
            throw;
        }
    }

    public async Task<string> UploadAsync(string fileName, byte[] fileContent, string contentType, CancellationToken cancellationToken = default)
    {
        try
        {
            var objectName = $"{Guid.NewGuid()}_{DateTime.UtcNow:yyyyMMddHHmmss}_{fileName}";

            var obj = new Google.Apis.Storage.v1.Data.Object
            {
                Name = objectName,
                ContentType = contentType
            };

            using (var stream = new MemoryStream(fileContent))
            {
                await _storageClient.UploadObjectAsync(_bucketName, objectName, contentType, stream, cancellationToken: cancellationToken);
            }

            var url = $"https://storage.googleapis.com/{_bucketName}/{objectName}";
            _logger.LogInformation("File uploaded successfully to {Url}", url);
            return url;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading file to Google Cloud Storage: {FileName}", fileName);
            throw;
        }
    }

    public async Task DeleteAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        try
        {
            var uri = new Uri(fileUrl);
            var objectName = uri.AbsolutePath.Substring(1);

            if (objectName.StartsWith(_bucketName + "/"))
            {
                objectName = objectName.Substring(_bucketName.Length + 1);
            }

            await _storageClient.DeleteObjectAsync(_bucketName, objectName, cancellationToken: cancellationToken);
            _logger.LogInformation("File deleted successfully from {Url}", fileUrl);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting file from Google Cloud Storage: {FileUrl}", fileUrl);
            throw;
        }
    }
}
