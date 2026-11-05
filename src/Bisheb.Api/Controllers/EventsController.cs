using System.Security.Claims;
using Bisheb.Infrastructure.Events;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bisheb.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EventsController : ControllerBase
{
    private readonly IMediator _mediator;

    public EventsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var events = await _mediator.Send(new GetEventsQuery { UserId = CurrentUserId }, cancellationToken);
        return Ok(events);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateEventRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return ValidationProblem("Title is required.");
        }

        if (request.End <= request.Start)
        {
            return ValidationProblem("End must be after start.");
        }

        var eventId = await _mediator.Send(
            new CreateEventCommand
            {
                UserId = CurrentUserId,
                Title = request.Title,
                Start = request.Start,
                End = request.End,
            },
            cancellationToken);

        return Created($"/api/events/{eventId}", new { id = eventId });
    }
}

public record CreateEventRequest(string Title, DateTime Start, DateTime End);
