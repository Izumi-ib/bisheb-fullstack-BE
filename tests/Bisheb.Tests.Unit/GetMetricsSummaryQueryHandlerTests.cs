using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Metrics;
using Xunit;

namespace Bisheb.Tests.Unit;

public class GetMetricsSummaryQueryHandlerTests
{
    [Fact]
    public async Task Handle_CountsEventsByType()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        db.MetricEvents.AddRange(
            new MetricEvent { Type = MetricEventType.SignUp },
            new MetricEvent { Type = MetricEventType.SignUp },
            new MetricEvent { Type = MetricEventType.TaskCreated });
        await db.SaveChangesAsync();
        var handler = new GetMetricsSummaryQueryHandler(db);

        // Act
        var summary = await handler.Handle(new GetMetricsSummaryQuery(), CancellationToken.None);

        // Assert
        Assert.Equal(2, summary["SignUp"]);
        Assert.Equal(1, summary["TaskCreated"]);
        Assert.False(summary.ContainsKey("LoginFailed"));
    }

    [Fact]
    public async Task Handle_ExcludesEventsOutsideRetentionWindow()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        db.MetricEvents.Add(new MetricEvent { Type = MetricEventType.SignUp, OccurredAt = DateTime.UtcNow - MetricsRetentionJob.RetentionWindow - TimeSpan.FromMinutes(1) });
        await db.SaveChangesAsync();
        var handler = new GetMetricsSummaryQueryHandler(db);

        // Act
        var summary = await handler.Handle(new GetMetricsSummaryQuery(), CancellationToken.None);

        // Assert
        Assert.False(summary.ContainsKey("SignUp"));
    }
}
