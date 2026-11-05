using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Metrics;
using Bisheb.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Tasks;

public class SetTaskDoneCommandHandler : IRequestHandler<SetTaskDoneCommand>
{
    private readonly BishebDbContext _db;
    private readonly IMetricsRecorder _metrics;

    public SetTaskDoneCommandHandler(BishebDbContext db, IMetricsRecorder metrics)
    {
        _db = db;
        _metrics = metrics;
    }

    public async Task Handle(SetTaskDoneCommand request, CancellationToken cancellationToken)
    {
        var task = await _db.Tasks.SingleOrDefaultAsync(t => t.Id == request.TaskId && t.UserId == request.UserId, cancellationToken)
            ?? throw new TaskNotFoundException(request.TaskId);

        task.IsDone = request.IsDone;
        await _db.SaveChangesAsync(cancellationToken);

        if (request.IsDone)
        {
            await _metrics.RecordAsync(MetricEventType.TaskCompleted, request.UserId, cancellationToken);
        }
    }
}
