using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.Auth.Staff;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[Route("api/staff/auth")]
[Authorize]
public sealed class StaffAuthController(IMediator mediator) : BaseController(mediator)
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IResult> Login([FromBody] LoginStaffCommand command, CancellationToken ct)
        => await SendAsync(command, ct);
    
    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IResult> Refresh([FromBody] RefreshStaffTokenCommand command, CancellationToken ct)
        => await SendAsync(command, ct);
    
    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<IResult> Logout(CancellationToken ct)
        => await SendAsync(new LogoutStaffCommand(), ct);
}