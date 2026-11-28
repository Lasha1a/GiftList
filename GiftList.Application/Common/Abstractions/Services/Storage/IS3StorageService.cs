namespace GiftList.Application.Common.Abstractions.Services.Storage;

public interface IS3StorageService
{
    Task<string> UploadAsync(string key, Stream content, string contentType, CancellationToken cancellationToken = default);
    Task<Stream> DownloadAsync(string key, CancellationToken cancellationToken = default);
    Task DeleteAsync(string key, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default);

    string GetPresignedUploadUrl(string key, string contentType, TimeSpan? ttl = null);
    string GetPresignedDownloadUrl(string key, TimeSpan? ttl = null);
    
    string GetPublicUrl(string key);
}