using System.Security.Claims;
using Bisheb.Infrastructure.Auth;
using Bisheb.Infrastructure.Metrics;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bisheb.Api.Controllers;

[ApiController]
[Route("api/admin/metrics")]
[Authorize]
public class AdminMetricsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminMetricsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Looked up fresh from the DB rather than a cookie claim — a claim is
    // fixed at sign-in time, so a user who became admin (or whose cookie
    // predates this check) would pass the sidebar's own /me-based check but
    // still get silently 403'd here until they signed out and back in.
    private async Task<bool> IsCurrentUserAdminAsync(CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _mediator.Send(new GetCurrentUserQuery { UserId = userId }, cancellationToken);
        return user?.IsAdmin ?? false;
    }

    // Plain StatusCode rather than Forbid(): with cookie auth, Forbid()
    // redirects to the (unconfigured) AccessDeniedPath instead of returning
    // a clean 403, which breaks a JSON API client.
    [HttpGet("summary")]
    public async Task<IActionResult> Summary(CancellationToken cancellationToken)
    {
        if (!await IsCurrentUserAdminAsync(cancellationToken))
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        var summary = await _mediator.Send(new GetMetricsSummaryQuery(), cancellationToken);
        return Ok(summary);
    }

    [HttpGet("funnel")]
    public async Task<IActionResult> Funnel(CancellationToken cancellationToken)
    {
        if (!await IsCurrentUserAdminAsync(cancellationToken))
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        var funnel = await _mediator.Send(new GetMetricsFunnelQuery(), cancellationToken);
        return Ok(funnel);
    }

    [HttpGet("timeseries")]
    public async Task<IActionResult> Timeseries(CancellationToken cancellationToken)
    {
        if (!await IsCurrentUserAdminAsync(cancellationToken))
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        var points = await _mediator.Send(new GetMetricsTimeseriesQuery(), cancellationToken);
        return Ok(points);
    }
}
