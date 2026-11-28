using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.Auth.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[AllowAnonymous]
[Route("api/user/auth")]
public sealed class UserAuthController(IMediator mediator) : BaseController(mediator)
{
    [HttpPost("register")]
    public async Task<IResult> Register([FromBody] RegisterUserCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [HttpPost("login")]
    public async Task<IResult> Login([FromBody] LoginUserCommand command, CancellationToken ct)
        => await SendAsync(command, ct);
    
    [HttpGet("external/init")]
    public async Task<IResult> InitExternal([FromQuery] InitExternalAuthCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [HttpGet("external/callback")]
    public async Task<IResult> ExternalCallback([FromQuery] ExternalAuthCallbackCommand command, CancellationToken ct)
        => await SendAsync(command, ct);
}