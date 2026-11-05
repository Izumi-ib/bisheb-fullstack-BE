using Bisheb.Core.Entities;

namespace Bisheb.Infrastructure.Metrics;

public interface IMetricsRecorder
{
    Task RecordAsync(MetricEventType type, Guid? userId, CancellationToken cancellationToken = default);
}
