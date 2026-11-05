using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Metrics;
using Bisheb.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Projects;

public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, ProjectSummary>
{
    // No color picker in v1 (CLAUDE.md: "Projects: name, color" is the whole
    // spec) — round-robin through the fixed palette already in the design
    // tokens so projects are at least visually distinct.
    private static readonly string[] Palette = ["orange", "blue", "green", "gray"];

    private readonly BishebDbContext _db;
    private readonly IMetricsRecorder _metrics;

    public CreateProjectCommandHandler(BishebDbContext db, IMetricsRecorder metrics)
    {
        _db = db;
        _metrics = metrics;
    }

    public async Task<ProjectSummary> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Name is required.", nameof(request.Name));
        }

        var existingCount = await _db.Projects.CountAsync(p => p.UserId == request.UserId, cancellationToken);
        var project = new Project
        {
            UserId = request.UserId,
            Name = request.Name.Trim(),
            Color = Palette[existingCount % Palette.Length],
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync(cancellationToken);

        await _metrics.RecordAsync(MetricEventType.ProjectCreated, request.UserId, cancellationToken);
        return new ProjectSummary(project.Id, project.Name, project.Color);
    }
}
