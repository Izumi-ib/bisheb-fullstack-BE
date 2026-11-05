using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Metrics;
using Bisheb.Infrastructure.Tasks;
using Xunit;

namespace Bisheb.Tests.Unit;

public class SetTaskDoneCommandHandlerTests
{
    [Fact]
    public async Task Handle_MarksOwnedTaskDone()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var userId = Guid.NewGuid();
        var task = new TaskItem { UserId = userId, Title = "Write ADR-001" };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        var handler = new SetTaskDoneCommandHandler(db, new MetricsRecorder(db));

        // Act
        await handler.Handle(new SetTaskDoneCommand { TaskId = task.Id, UserId = userId, IsDone = true }, CancellationToken.None);

        // Assert
        var saved = db.Tasks.Single(t => t.Id == task.Id);
        Assert.True(saved.IsDone);
    }

    [Fact]
    public async Task Handle_WithAnotherUsersTask_ThrowsTaskNotFoundException()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var task = new TaskItem { UserId = Guid.NewGuid(), Title = "Not yours" };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        var handler = new SetTaskDoneCommandHandler(db, new MetricsRecorder(db));

        // Act & Assert
        await Assert.ThrowsAsync<TaskNotFoundException>(
            () => handler.Handle(new SetTaskDoneCommand { TaskId = task.Id, UserId = Guid.NewGuid(), IsDone = true }, CancellationToken.None));
    }
}
