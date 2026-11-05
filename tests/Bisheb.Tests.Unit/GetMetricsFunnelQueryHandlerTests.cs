using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Metrics;
using Xunit;

namespace Bisheb.Tests.Unit;

public class GetMetricsFunnelQueryHandlerTests
{
    [Fact]
    public async Task Handle_NarrowsCountsThroughEachStep()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var fullFunnelUser = Guid.NewGuid();
        var stalledAfterSignUp = Guid.NewGuid();
        var stalledAfterTask = Guid.NewGuid();

        db.MetricEvents.AddRange(
            new MetricEvent { Type = MetricEventType.SignUp, UserId = fullFunnelUser },
            new MetricEvent { Type = MetricEventType.TaskCreated, UserId = fullFunnelUser },
            new MetricEvent { Type = MetricEventType.TaskScheduled, UserId = fullFunnelUser },
            new MetricEvent { Type = MetricEventType.SignUp, UserId = stalledAfterSignUp },
            new MetricEvent { Type = MetricEventType.SignUp, UserId = stalledAfterTask },
            new MetricEvent { Type = MetricEventType.TaskCreated, UserId = stalledAfterTask });
        await db.SaveChangesAsync();
        var handler = new GetMetricsFunnelQueryHandler(db);

        // Act
        var funnel = await handler.Handle(new GetMetricsFunnelQuery(), CancellationToken.None);

        // Assert
        Assert.Equal(3, funnel.SignedUp);
        Assert.Equal(2, funnel.CreatedFirstTask);
        Assert.Equal(1, funnel.ScheduledFirstTimeBlock);
    }

    [Fact]
    public async Task Handle_IgnoresTaskCreatedByUserWhoDidNotSignUpInWindow()
    {
        // Arrange — a task created by a user with no SignUp event in the
        // window (e.g. they signed up before retention cut it) must not
        // count toward the funnel.
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        db.MetricEvents.Add(new MetricEvent { Type = MetricEventType.TaskCreated, UserId = Guid.NewGuid() });
        await db.SaveChangesAsync();
        var handler = new GetMetricsFunnelQueryHandler(db);

        // Act
        var funnel = await handler.Handle(new GetMetricsFunnelQuery(), CancellationToken.None);

        // Assert
        Assert.Equal(0, funnel.SignedUp);
        Assert.Equal(0, funnel.CreatedFirstTask);
    }
}
