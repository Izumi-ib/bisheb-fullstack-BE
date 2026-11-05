using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Tasks;
using Xunit;

namespace Bisheb.Tests.Unit;

public class GetTasksQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsOnlyTasksForTheRequestedUser()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        db.Tasks.AddRange(
            new TaskItem { UserId = userId, Title = "Mine" },
            new TaskItem { UserId = otherUserId, Title = "Not mine" });
        await db.SaveChangesAsync();
        var handler = new GetTasksQueryHandler(db);

        // Act
        var result = await handler.Handle(new GetTasksQuery { UserId = userId }, CancellationToken.None);

        // Assert
        Assert.Single(result);
        Assert.Equal("Mine", result[0].Title);
    }

    [Fact]
    public async Task Handle_WithNoTasks_ReturnsEmptyList()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var handler = new GetTasksQueryHandler(db);

        // Act
        var result = await handler.Handle(new GetTasksQuery { UserId = Guid.NewGuid() }, CancellationToken.None);

        // Assert
        Assert.Empty(result);
    }
}
