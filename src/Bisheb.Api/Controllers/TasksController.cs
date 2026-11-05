using System.Security.Claims;
using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bisheb.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;

    public TasksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var tasks = await _mediator.Send(new GetTasksQuery { UserId = CurrentUserId }, cancellationToken);
        return Ok(tasks);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return ValidationProblem("Title is required.");
        }

        var taskId = await _mediator.Send(
            new CreateTaskCommand
            {
                UserId = CurrentUserId,
                Title = request.Title,
                DueDate = request.DueDate,
                Priority = request.Priority ?? TaskPriority.Medium,
                ProjectId = request.ProjectId,
                EstimatedDurationMinutes = request.EstimatedDurationMinutes,
                ScheduledStart = request.ScheduledStart,
            },
            cancellationToken);

        return Created($"/api/tasks/{taskId}", new { id = taskId });
    }

    [HttpPatch("{id}/done")]
    public async Task<IActionResult> SetDone(Guid id, SetTaskDoneRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(new SetTaskDoneCommand { TaskId = id, UserId = CurrentUserId, IsDone = request.IsDone }, cancellationToken);
        }
        catch (TaskNotFoundException)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPatch("{id}/schedule")]
    public async Task<IActionResult> Schedule(Guid id, ScheduleTaskRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(
                new ScheduleTaskCommand
                {
                    TaskId = id,
                    UserId = CurrentUserId,
                    ScheduledStart = request.ScheduledStart,
                    EstimatedDurationMinutes = request.EstimatedDurationMinutes,
                },
                cancellationToken);
        }
        catch (TaskNotFoundException)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPatch("{id}/due-date")]
    public async Task<IActionResult> SetDueDate(Guid id, SetTaskDueDateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(new SetTaskDueDateCommand { TaskId = id, UserId = CurrentUserId, DueDate = request.DueDate }, cancellationToken);
        }
        catch (TaskNotFoundException)
        {
            return NotFound();
        }

        return NoContent();
    }
}

public record CreateTaskRequest(
    string Title,
    DateTime? DueDate = null,
    TaskPriority? Priority = null,
    Guid? ProjectId = null,
    int? EstimatedDurationMinutes = null,
    DateTime? ScheduledStart = null);

public record SetTaskDoneRequest(bool IsDone);

public record ScheduleTaskRequest(DateTime ScheduledStart, int? EstimatedDurationMinutes = null);

public record SetTaskDueDateRequest(DateTime DueDate);
