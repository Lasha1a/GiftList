using GiftList.Application.Common.Abstractions.Services.Storage;
using GiftList.Domain.Entities.ContextDb.StoredFiles;

namespace GiftList.Application.Features.Files.Queries;

public sealed record GetFileUrlQuery(Guid FileId) : IRequest<string>;

public sealed class GetFileUrlQueryHandler(
    IUnitOfWork unitOfWork,
    IS3StorageService s3StorageService)
    : IRequestHandler<GetFileUrlQuery, string>
{
    public async ValueTask<Result<string>> Handle(
        GetFileUrlQuery query,
        CancellationToken cancellationToken)
    {
        var file = await unitOfWork.Repository<StoredFile>()
            .GetQueryable()
            .FirstOrDefaultAsync(f => f.Id == query.FileId, cancellationToken);

        if (file is null)
            return Result.Failure<string>("File not found.", "NotFound");

        return Result.Success(s3StorageService.GetPresignedDownloadUrl(file.StorageKey));
    }
}