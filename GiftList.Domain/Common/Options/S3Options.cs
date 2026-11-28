namespace GiftList.Domain.Common.Options;

public sealed class S3Options
{
    public const string SectionName = "S3";

    public string BucketName { get; init; } = string.Empty;
    public string Region { get; init; } = string.Empty;
    public string AccessKey { get; init; } = string.Empty;
    public string SecretKey { get; init; } = string.Empty;

    public TimeSpan DefaultUploadUrlTtl { get; init; } = TimeSpan.FromMinutes(15);
    public TimeSpan DefaultDownloadUrlTtl { get; init; } = TimeSpan.FromHours(1);
}