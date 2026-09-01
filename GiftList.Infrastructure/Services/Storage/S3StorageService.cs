using System.Net;
using Amazon.S3;
using Amazon.S3.Model;
using GiftList.Application.Common.Abstractions.Services.Storage;
using GiftList.Domain.Common.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GiftList.Infrastructure.Services.Storage;

public sealed class S3StorageService(
    IAmazonS3 s3,
    IOptions<S3Options> s3Options,
    ILogger<S3StorageService> logger) : IS3StorageService
{
    private string Bucket => s3Options.Value.BucketName;

    public async Task<string> UploadAsync(string key, Stream content, string contentType, CancellationToken cancellationToken = default)
    {
        await s3.PutObjectAsync(new PutObjectRequest
        {
            BucketName = Bucket,
            Key = key,
            InputStream = content,
            ContentType = contentType
        }, cancellationToken);

        logger.LogInformation("Uploaded object {Key} to bucket {Bucket}", key, Bucket);
        return key;
    }

    public async Task<Stream> DownloadAsync(string key, CancellationToken cancellationToken = default)
    {
        var response = await s3.GetObjectAsync(Bucket, key, cancellationToken);
        return response.ResponseStream;
    }

    public async Task DeleteAsync(string key, CancellationToken cancellationToken = default)
    {
        await s3.DeleteObjectAsync(Bucket, key, cancellationToken);
        logger.LogInformation("Deleted object {Key} from bucket {Bucket}", key, Bucket);
    }

    public async Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            await s3.GetObjectMetadataAsync(Bucket, key, cancellationToken);
            return true;
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }
    }

    public string GetPresignedUploadUrl(string key, string contentType, TimeSpan? ttl = null)
        => s3.GetPreSignedURL(new GetPreSignedUrlRequest
        {
            BucketName = Bucket,
            Key = key,
            Verb = HttpVerb.PUT,
            ContentType = contentType,
            Expires = DateTime.UtcNow.Add(ttl ?? s3Options.Value.DefaultUploadUrlTtl)
        });

    public string GetPresignedDownloadUrl(string key, TimeSpan? ttl = null)
        => s3.GetPreSignedURL(new GetPreSignedUrlRequest
        {
            BucketName = Bucket,
            Key = key,
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.Add(ttl ?? s3Options.Value.DefaultDownloadUrlTtl)
        });
    
    public string GetPublicUrl(string key)
        => $"https://{Bucket}.s3.{s3Options.Value.Region}.amazonaws.com/{key}";
}