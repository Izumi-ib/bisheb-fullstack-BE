using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Metrics;
using Bisheb.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Tasks;

public class ScheduleTaskCommandHandler : IRequestHandler<ScheduleTaskCommand>
{
    private readonly BishebDbContext _db;
    private readonly IMetricsRecorder _metrics;

    public ScheduleTaskCommandHandler(BishebDbContext db, IMetricsRecorder metrics)
    {
        _db = db;
        _metrics = metrics;
    }

    public async Task Handle(ScheduleTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _db.Tasks.SingleOrDefaultAsync(t => t.Id == request.TaskId && t.UserId == request.UserId, cancellationToken)
            ?? throw new TaskNotFoundException(request.TaskId);

        task.ScheduledStart = request.ScheduledStart;
        if (request.EstimatedDurationMinutes.HasValue)
        {
            task.EstimatedDurationMinutes = request.EstimatedDurationMinutes;
        }
        await _db.SaveChangesAsync(cancellationToken);

        await _metrics.RecordAsync(MetricEventType.TaskScheduled, request.UserId, cancellationToken);
    }
}
