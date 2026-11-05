using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Tasks;
using Xunit;

namespace Bisheb.Tests.Unit;

public class SetTaskDueDateCommandHandlerTests
{
    [Fact]
    public async Task Handle_SetsDueDate()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var userId = Guid.NewGuid();
        var task = new TaskItem { UserId = userId, Title = "Pick literature review sources" };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        var handler = new SetTaskDueDateCommandHandler(db);
        var dueDate = new DateTime(2026, 10, 5, 0, 0, 0, DateTimeKind.Utc);

        // Act
        await handler.Handle(new SetTaskDueDateCommand { TaskId = task.Id, UserId = userId, DueDate = dueDate }, CancellationToken.None);

        // Assert
        var saved = db.Tasks.Single(t => t.Id == task.Id);
        Assert.Equal(dueDate, saved.DueDate);
    }

    [Fact]
    public async Task Handle_WithAnotherUsersTask_ThrowsTaskNotFoundException()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var task = new TaskItem { UserId = Guid.NewGuid(), Title = "Not yours" };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        var handler = new SetTaskDueDateCommandHandler(db);

        // Act & Assert
        await Assert.ThrowsAsync<TaskNotFoundException>(
            () => handler.Handle(new SetTaskDueDateCommand { TaskId = task.Id, UserId = Guid.NewGuid(), DueDate = DateTime.UtcNow }, CancellationToken.None));
    }
}
