using Bisheb.Infrastructure.Events;
using Bisheb.Infrastructure.Metrics;
using Xunit;

namespace Bisheb.Tests.Unit;

public class CreateEventCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithValidRange_PersistsEventAndReturnsId()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var handler = new CreateEventCommandHandler(db, new MetricsRecorder(db));
        var userId = Guid.NewGuid();
        var start = new DateTime(2026, 9, 28, 9, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 9, 28, 10, 30, 0, DateTimeKind.Utc);
        var command = new CreateEventCommand { UserId = userId, Title = "Sprint planning", Start = start, End = end };

        // Act
        var eventId = await handler.Handle(command, CancellationToken.None);

        // Assert
        var saved = db.Events.Single(e => e.Id == eventId);
        Assert.Equal("Sprint planning", saved.Title);
        Assert.Equal(userId, saved.UserId);
        Assert.Equal(start, saved.Start);
        Assert.Equal(end, saved.End);
    }

    [Fact]
    public async Task Handle_WithBlankTitle_ThrowsArgumentException()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var handler = new CreateEventCommandHandler(db, new MetricsRecorder(db));
        var command = new CreateEventCommand
        {
            UserId = Guid.NewGuid(),
            Title = "   ",
            Start = DateTime.UtcNow,
            End = DateTime.UtcNow.AddHours(1),
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithEndBeforeStart_ThrowsArgumentException()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var handler = new CreateEventCommandHandler(db, new MetricsRecorder(db));
        var now = DateTime.UtcNow;
        var command = new CreateEventCommand { UserId = Guid.NewGuid(), Title = "Invalid", Start = now, End = now.AddMinutes(-30) };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(command, CancellationToken.None));
    }
}
