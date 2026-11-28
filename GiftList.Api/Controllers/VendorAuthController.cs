using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.Auth.Vendors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[Route("api/vendor/auth")]
public sealed class VendorAuthController(IMediator mediator) : BaseController(mediator)
{
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IResult> Register([FromBody] RegisterVendorCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [AllowAnonymous]
    [HttpGet("verify-email")]
    public async Task<IResult> VerifyEmail([FromQuery] VerifyVendorEmailCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IResult> Login([FromBody] LoginVendorCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [Authorize]
    [HttpPost("vendors/{vendorId}/approve")]
    public async Task<IResult> ApproveVendor(Guid vendorId, CancellationToken ct)
        => await SendAsync(new ApproveVendorCommand(vendorId), ct);

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IResult> Refresh([FromBody] RefreshVendorTokenCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [Authorize]
    [HttpPost("logout")]
    public async Task<IResult> Logout(CancellationToken ct)
        => await SendAsync(new LogoutVendorCommand(), ct);
}