using GiftList.Application.Common.Abstractions.Services.Storage;
using GiftList.Domain.Entities.ContextDb.StoredFiles;
using GiftList.Domain.Entities.ContextDb.StoredFiles.Enums;

namespace GiftList.Application.Features.Files.Commands;

public sealed record RequestFileUploadCommand(
    string FileName,
    string MimeType,
    long FileSizeBytes,
    FileSource Source) : IRequest<RequestFileUploadResponse>;

public sealed record RequestFileUploadResponse(
    Guid FileId,
    string UploadUrl,      // presigned PUT — client uploads here
    string PublicUrl);     // permanent public URL — client stores this as ImageUrl

public sealed class RequestFileUploadCommandValidator : AbstractValidator<RequestFileUploadCommand>
{
    private static readonly string[] AllowedMime = ["image/jpeg", "image/png", "image/webp"];

    public RequestFileUploadCommandValidator()
    {
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.MimeType)
            .Must(m => AllowedMime.Contains(m))
            .WithMessage("Only JPEG, PNG, and WebP images are allowed.");
        RuleFor(x => x.FileSizeBytes)
            .GreaterThan(0)
            .LessThanOrEqualTo(5 * 1024 * 1024)
            .WithMessage("File must be under 5MB.");
        RuleFor(x => x.Source).IsInEnum().NotEqual(FileSource.None);
    }
}

public sealed class RequestFileUploadCommandHandler(
    IUnitOfWork unitOfWork,
    IS3StorageService s3StorageService,
    IUserContext userContext)
    : IRequestHandler<RequestFileUploadCommand, RequestFileUploadResponse>
{
    public async ValueTask<Result<RequestFileUploadResponse>> Handle(
        RequestFileUploadCommand command,
        CancellationToken cancellationToken)
    {
        var storageKey = $"uploads/{Guid.NewGuid():N}/{command.FileName}";

        var storedFile = new StoredFile(
            fileName: command.FileName,
            fileSizeBytes: command.FileSizeBytes,
            mimeType: command.MimeType,
            source: command.Source,
            storageKey: storageKey,
            uploadedByUserId: userContext.Id);

        storedFile.SetCreationTracking(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<StoredFile>().AddAsync(storedFile, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var uploadUrl = s3StorageService.GetPresignedUploadUrl(storageKey, command.MimeType);
        var publicUrl = s3StorageService.GetPublicUrl(storageKey);

        return Result.Success(new RequestFileUploadResponse(
            storedFile.Id,
            uploadUrl,
            publicUrl));
    }
}