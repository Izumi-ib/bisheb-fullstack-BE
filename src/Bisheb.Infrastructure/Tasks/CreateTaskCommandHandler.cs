using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Metrics;
using Bisheb.Persistence;
using MediatR;

namespace Bisheb.Infrastructure.Tasks;

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Guid>
{
    private readonly BishebDbContext _db;
    private readonly IMetricsRecorder _metrics;

    public CreateTaskCommandHandler(BishebDbContext db, IMetricsRecorder metrics)
    {
        _db = db;
        _metrics = metrics;
    }

    public async Task<Guid> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ArgumentException("Title is required.", nameof(request.Title));
        }

        var task = new TaskItem
        {
            UserId = request.UserId,
            Title = request.Title.Trim(),
            DueDate = request.DueDate,
            Priority = request.Priority,
            ProjectId = request.ProjectId,
            EstimatedDurationMinutes = request.EstimatedDurationMinutes,
            ScheduledStart = request.ScheduledStart,
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync(cancellationToken);

        await _metrics.RecordAsync(MetricEventType.TaskCreated, request.UserId, cancellationToken);
        return task.Id;
    }
}
