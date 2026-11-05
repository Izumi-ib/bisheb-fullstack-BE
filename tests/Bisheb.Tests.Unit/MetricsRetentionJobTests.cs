using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Metrics;
using Xunit;

namespace Bisheb.Tests.Unit;

public class MetricsRetentionJobTests
{
    [Fact]
    public async Task PurgeOldEventsAsync_RemovesEventsOlderThanRetentionWindow_KeepsRecentOnes()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var oldEvent = new MetricEvent { Type = MetricEventType.SignUp, OccurredAt = DateTime.UtcNow - MetricsRetentionJob.RetentionWindow - TimeSpan.FromMinutes(1) };
        var recentEvent = new MetricEvent { Type = MetricEventType.SignUp, OccurredAt = DateTime.UtcNow };
        db.MetricEvents.AddRange(oldEvent, recentEvent);
        await db.SaveChangesAsync();
        var job = new MetricsRetentionJob(db);

        // Act
        await job.PurgeOldEventsAsync(CancellationToken.None);

        // Assert
        var remaining = db.MetricEvents.Select(e => e.Id).ToList();
        Assert.DoesNotContain(oldEvent.Id, remaining);
        Assert.Contains(recentEvent.Id, remaining);
    }
}
