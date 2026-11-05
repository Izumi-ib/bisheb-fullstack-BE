using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Events;
using Xunit;

namespace Bisheb.Tests.Unit;

public class GetEventsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsOnlyEventsForTheRequestedUserOrderedByStart()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var baseTime = new DateTime(2026, 9, 28, 9, 0, 0, DateTimeKind.Utc);
        db.Events.AddRange(
            new EventItem { UserId = userId, Title = "Later", Start = baseTime.AddHours(2), End = baseTime.AddHours(3) },
            new EventItem { UserId = userId, Title = "Earlier", Start = baseTime, End = baseTime.AddHours(1) },
            new EventItem { UserId = otherUserId, Title = "Not mine", Start = baseTime, End = baseTime.AddHours(1) });
        await db.SaveChangesAsync();
        var handler = new GetEventsQueryHandler(db);

        // Act
        var result = await handler.Handle(new GetEventsQuery { UserId = userId }, CancellationToken.None);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Earlier", result[0].Title);
        Assert.Equal("Later", result[1].Title);
    }

    [Fact]
    public async Task Handle_WithNoEvents_ReturnsEmptyList()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var handler = new GetEventsQueryHandler(db);

        // Act
        var result = await handler.Handle(new GetEventsQuery { UserId = Guid.NewGuid() }, CancellationToken.None);

        // Assert
        Assert.Empty(result);
    }
}
