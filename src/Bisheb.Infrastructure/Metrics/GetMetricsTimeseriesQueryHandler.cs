using Bisheb.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Metrics;

public class GetMetricsTimeseriesQueryHandler : IRequestHandler<GetMetricsTimeseriesQuery, List<MetricsTimeseriesPoint>>
{
    private readonly BishebDbContext _db;

    public GetMetricsTimeseriesQueryHandler(BishebDbContext db)
    {
        _db = db;
    }

    public async Task<List<MetricsTimeseriesPoint>> Handle(GetMetricsTimeseriesQuery request, CancellationToken cancellationToken)
    {
        var cutoff = DateTime.UtcNow - MetricsRetentionJob.RetentionWindow;

        var occurredAtTimes = await _db.MetricEvents
            .Where(e => e.OccurredAt >= cutoff)
            .Select(e => e.OccurredAt)
            .ToListAsync(cancellationToken);

        return occurredAtTimes
            .GroupBy(t => new DateTime(t.Year, t.Month, t.Day, t.Hour, 0, 0, DateTimeKind.Utc))
            .Select(g => new MetricsTimeseriesPoint(g.Key, g.Count()))
            .OrderBy(p => p.HourUtc)
            .ToList();
    }
}
