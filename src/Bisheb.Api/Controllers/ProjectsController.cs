using System.Security.Claims;
using Bisheb.Infrastructure.Projects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bisheb.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProjectsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var projects = await _mediator.Send(new GetProjectsQuery { UserId = CurrentUserId }, cancellationToken);
        return Ok(projects);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProjectRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return ValidationProblem("Name is required.");
        }

        var project = await _mediator.Send(new CreateProjectCommand { UserId = CurrentUserId, Name = request.Name }, cancellationToken);
        return Created($"/api/projects/{project.Id}", project);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Rename(Guid id, RenameProjectRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return ValidationProblem("Name is required.");
        }

        try
        {
            await _mediator.Send(new RenameProjectCommand { ProjectId = id, UserId = CurrentUserId, Name = request.Name }, cancellationToken);
        }
        catch (ProjectNotFoundException)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(new DeleteProjectCommand { ProjectId = id, UserId = CurrentUserId }, cancellationToken);
        }
        catch (ProjectNotFoundException)
        {
            return NotFound();
        }

        return NoContent();
    }
}

public record CreateProjectRequest(string Name);

public record RenameProjectRequest(string Name);
