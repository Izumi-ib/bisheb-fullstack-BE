using MediatR;

namespace Bisheb.Infrastructure.Metrics;

// Hourly event counts across the retention window (which is itself only a
// day, so hourly buckets — not daily — are what's meaningful to chart).
public class GetMetricsTimeseriesQuery : IRequest<List<MetricsTimeseriesPoint>>
{
}

public record MetricsTimeseriesPoint(DateTime HourUtc, int Count);
