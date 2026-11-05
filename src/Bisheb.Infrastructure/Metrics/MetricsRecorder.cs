using Bisheb.Core.Entities;
using Bisheb.Persistence;

namespace Bisheb.Infrastructure.Metrics;

// Saves itself rather than relying on the caller's own SaveChangesAsync —
// handlers that only throw (e.g. a rejected sign-in) never reach their own
// save, so a metric event would otherwise be lost on exactly the failure
// paths we care most about recording.
public class MetricsRecorder : IMetricsRecorder
{
    private readonly BishebDbContext _db;

    public MetricsRecorder(BishebDbContext db)
    {
        _db = db;
    }

    public async Task RecordAsync(MetricEventType type, Guid? userId, CancellationToken cancellationToken = default)
    {
        _db.MetricEvents.Add(new MetricEvent { Type = type, UserId = userId });
        await _db.SaveChangesAsync(cancellationToken);
    }
}
