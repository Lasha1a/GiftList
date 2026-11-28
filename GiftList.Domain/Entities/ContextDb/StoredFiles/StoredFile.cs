using GiftList.Domain.Common.Entities;
using GiftList.Domain.Entities.ContextDb.StoredFiles.Enums;

namespace GiftList.Domain.Entities.ContextDb.StoredFiles;

public class StoredFile : AuditableEntity
{
    public string FileName { get; private set; } = string.Empty;
    public long FileSizeBytes { get; private set; }
    public string MimeType { get; private set; } = string.Empty;
    public FileSource Source { get; private set; }
    public string StorageKey { get; private set; } = string.Empty;
    public Guid UploadedByUserId { get; private set; }

    public StoredFile() { }

    public StoredFile(
        string fileName,
        long fileSizeBytes,
        string mimeType,
        FileSource source,
        string storageKey,
        Guid uploadedByUserId)
    {
        FileName = fileName;
        FileSizeBytes = fileSizeBytes;
        MimeType = mimeType;
        Source = source;
        StorageKey = storageKey;
        UploadedByUserId = uploadedByUserId;
    }

    public void SetStorageKey(string storageKey, string modifiedBy, string? ipAddress)
    {
        StorageKey = storageKey;
        SetModificationTracking(modifiedBy, ipAddress);
    }
}