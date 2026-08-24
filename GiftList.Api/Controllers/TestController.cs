using GiftList.Infrastructure.Jobs;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[ApiController]
[Route("api/test")]
public sealed class TestController : ControllerBase
{
    // TEMPORARY — remove after testing reminders
    [HttpPost("run-reminders")]
    public async Task<IResult> RunReminders([FromServices] EventReminderJob job, CancellationToken ct)
    {
        await job.ExecuteAsync(ct);
        return TypedResults.Ok();
    }
}