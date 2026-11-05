using MediatR;

namespace Bisheb.Infrastructure.Metrics;

// Counts per event type within the retention window. Missing a type entirely
// just means zero of that kind happened — the dashboard treats absence as 0.
public class GetMetricsSummaryQuery : IRequest<Dictionary<string, int>>
{
}
