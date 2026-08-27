using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.Files.Commands;
using GiftList.Application.Features.Files.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[Authorize]
[Route("api/files")]
public sealed class FilesController(IMediator mediator) : BaseController(mediator)
{
    [HttpPost("request-upload")]
    public async Task<IResult> RequestUpload([FromBody] RequestFileUploadCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [HttpGet("{fileId:guid}/url")]
    public async Task<IResult> GetUrl(Guid fileId, CancellationToken ct)
        => await SendAsync(new GetFileUrlQuery(fileId), ct);
}