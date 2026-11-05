using MediatR;

namespace Bisheb.Infrastructure.Metrics;

// Activation funnel for users who signed up within the retention window:
// signed up -> created a first task -> scheduled a first time block.
public class GetMetricsFunnelQuery : IRequest<MetricsFunnel>
{
}

public record MetricsFunnel(int SignedUp, int CreatedFirstTask, int ScheduledFirstTimeBlock);
