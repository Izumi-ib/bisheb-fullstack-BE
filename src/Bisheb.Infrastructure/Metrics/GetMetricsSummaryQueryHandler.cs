using Bisheb.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Metrics;

public class GetMetricsSummaryQueryHandler : IRequestHandler<GetMetricsSummaryQuery, Dictionary<string, int>>
{
    private readonly BishebDbContext _db;

    public GetMetricsSummaryQueryHandler(BishebDbContext db)
    {
        _db = db;
    }

    public async Task<Dictionary<string, int>> Handle(GetMetricsSummaryQuery request, CancellationToken cancellationToken)
    {
        var cutoff = DateTime.UtcNow - MetricsRetentionJob.RetentionWindow;

        var counts = await _db.MetricEvents
            .Where(e => e.OccurredAt >= cutoff)
            .GroupBy(e => e.Type)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return counts.ToDictionary(c => c.Type.ToString(), c => c.Count);
    }
}
