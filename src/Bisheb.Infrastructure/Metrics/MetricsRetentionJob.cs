using Bisheb.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Metrics;

// Hangfire recurring job (registered in Program.cs). Rolling 1-day window on
// purpose — these are presentation-demo metrics, not a permanent audit log.
public class MetricsRetentionJob
{
    public static readonly TimeSpan RetentionWindow = TimeSpan.FromDays(1);

    private readonly BishebDbContext _db;

    public MetricsRetentionJob(BishebDbContext db)
    {
        _db = db;
    }

    public async Task PurgeOldEventsAsync(CancellationToken cancellationToken)
    {
        var cutoff = DateTime.UtcNow - RetentionWindow;
        var stale = await _db.MetricEvents.Where(e => e.OccurredAt < cutoff).ToListAsync(cancellationToken);
        _db.MetricEvents.RemoveRange(stale);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
