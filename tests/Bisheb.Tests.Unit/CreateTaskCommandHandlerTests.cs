using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Metrics;
using Bisheb.Infrastructure.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Bisheb.Tests.Unit;

public class CreateTaskCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithValidTitle_PersistsTaskAndReturnsId()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var handler = new CreateTaskCommandHandler(db, new MetricsRecorder(db));
        var userId = Guid.NewGuid();
        var command = new CreateTaskCommand { UserId = userId, Title = "Write ADR-001" };

        // Act
        var taskId = await handler.Handle(command, CancellationToken.None);

        // Assert
        var saved = await db.Tasks.SingleAsync(t => t.Id == taskId);
        Assert.Equal("Write ADR-001", saved.Title);
        Assert.Equal(userId, saved.UserId);
        Assert.Equal(TaskPriority.Medium, saved.Priority);
        Assert.False(saved.IsDone);
    }

    [Fact]
    public async Task Handle_WithBlankTitle_ThrowsArgumentException()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var handler = new CreateTaskCommandHandler(db, new MetricsRecorder(db));
        var command = new CreateTaskCommand { UserId = Guid.NewGuid(), Title = "   " };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(command, CancellationToken.None));
    }
}
