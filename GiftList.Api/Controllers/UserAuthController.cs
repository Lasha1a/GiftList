using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.Auth.Users;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[Route("api/user/auth")]
public sealed class UserAuthController(IMediator mediator) : BaseController(mediator)
{
    [HttpPost("register")]
    public async Task<IResult> Register([FromBody] RegisterUserCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [HttpPost("login")]
    public async Task<IResult> Login([FromBody] LoginUserCommand command, CancellationToken ct)
        => await SendAsync(command, ct);
    
    [HttpPost("verify-phone")]
    public async Task<IResult> VerifyPhone([FromBody] VerifyPhoneCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [HttpPost("resend-otp")]
    public async Task<IResult> ResendOtp([FromBody] ResendOtpCommand command, CancellationToken ct)
        => await SendAsync(command, ct);
}