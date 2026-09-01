using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.Files.Commands;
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
    
}