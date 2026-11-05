using Bisheb.Core.Entities;
using Bisheb.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Metrics;

public class GetMetricsFunnelQueryHandler : IRequestHandler<GetMetricsFunnelQuery, MetricsFunnel>
{
    private readonly BishebDbContext _db;

    public GetMetricsFunnelQueryHandler(BishebDbContext db)
    {
        _db = db;
    }

    public async Task<MetricsFunnel> Handle(GetMetricsFunnelQuery request, CancellationToken cancellationToken)
    {
        var cutoff = DateTime.UtcNow - MetricsRetentionJob.RetentionWindow;

        var signedUp = await UserIdsForAsync(MetricEventType.SignUp, cutoff, null, cancellationToken);
        var createdFirstTask = await UserIdsForAsync(MetricEventType.TaskCreated, cutoff, signedUp, cancellationToken);
        var scheduledFirstTimeBlock = await UserIdsForAsync(MetricEventType.TaskScheduled, cutoff, createdFirstTask, cancellationToken);

        return new MetricsFunnel(signedUp.Count, createdFirstTask.Count, scheduledFirstTimeBlock.Count);
    }

    private async Task<HashSet<Guid>> UserIdsForAsync(
        MetricEventType type, DateTime cutoff, HashSet<Guid>? restrictTo, CancellationToken cancellationToken)
    {
        var query = _db.MetricEvents.Where(e => e.Type == type && e.OccurredAt >= cutoff && e.UserId != null);
        if (restrictTo is not null)
        {
            query = query.Where(e => restrictTo.Contains(e.UserId!.Value));
        }

        var userIds = await query.Select(e => e.UserId!.Value).Distinct().ToListAsync(cancellationToken);
        return userIds.ToHashSet();
    }
}
