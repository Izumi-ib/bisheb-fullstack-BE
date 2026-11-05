using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Metrics;
using Bisheb.Infrastructure.Tasks;
using Xunit;

namespace Bisheb.Tests.Unit;

public class ScheduleTaskCommandHandlerTests
{
    [Fact]
    public async Task Handle_SetsScheduledStartAndDuration()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var userId = Guid.NewGuid();
        var task = new TaskItem { UserId = userId, Title = "Fill out captions" };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        var handler = new ScheduleTaskCommandHandler(db, new MetricsRecorder(db));
        var start = new DateTime(2026, 10, 5, 13, 30, 0, DateTimeKind.Utc);

        // Act
        await handler.Handle(
            new ScheduleTaskCommand { TaskId = task.Id, UserId = userId, ScheduledStart = start, EstimatedDurationMinutes = 30 },
            CancellationToken.None);

        // Assert
        var saved = db.Tasks.Single(t => t.Id == task.Id);
        Assert.Equal(start, saved.ScheduledStart);
        Assert.Equal(30, saved.EstimatedDurationMinutes);
    }

    [Fact]
    public async Task Handle_WithoutDuration_LeavesExistingDurationUnchanged()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var userId = Guid.NewGuid();
        var task = new TaskItem { UserId = userId, Title = "Already has a duration", EstimatedDurationMinutes = 60 };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        var handler = new ScheduleTaskCommandHandler(db, new MetricsRecorder(db));

        // Act
        await handler.Handle(
            new ScheduleTaskCommand { TaskId = task.Id, UserId = userId, ScheduledStart = DateTime.UtcNow },
            CancellationToken.None);

        // Assert
        var saved = db.Tasks.Single(t => t.Id == task.Id);
        Assert.Equal(60, saved.EstimatedDurationMinutes);
    }

    [Fact]
    public async Task Handle_WithAnotherUsersTask_ThrowsTaskNotFoundException()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var task = new TaskItem { UserId = Guid.NewGuid(), Title = "Not yours" };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        var handler = new ScheduleTaskCommandHandler(db, new MetricsRecorder(db));

        // Act & Assert
        await Assert.ThrowsAsync<TaskNotFoundException>(
            () => handler.Handle(new ScheduleTaskCommand { TaskId = task.Id, UserId = Guid.NewGuid(), ScheduledStart = DateTime.UtcNow }, CancellationToken.None));
    }
}
