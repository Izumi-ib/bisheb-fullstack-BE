using Bisheb.Infrastructure.Metrics;
using Bisheb.Infrastructure.Projects;
using Xunit;

namespace Bisheb.Tests.Unit;

public class CreateProjectCommandHandlerTests
{
    [Fact]
    public async Task Handle_FirstProjectForUser_GetsFirstPaletteColor()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var handler = new CreateProjectCommandHandler(db, new MetricsRecorder(db));

        // Act
        var result = await handler.Handle(new CreateProjectCommand { UserId = Guid.NewGuid(), Name = "Diploma" }, CancellationToken.None);

        // Assert
        Assert.Equal("Diploma", result.Name);
        Assert.Equal("orange", result.Color);
    }

    [Fact]
    public async Task Handle_AssignsColorsRoundRobinPerUser()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var userId = Guid.NewGuid();
        var handler = new CreateProjectCommandHandler(db, new MetricsRecorder(db));

        // Act
        var first = await handler.Handle(new CreateProjectCommand { UserId = userId, Name = "Diploma" }, CancellationToken.None);
        var second = await handler.Handle(new CreateProjectCommand { UserId = userId, Name = "University" }, CancellationToken.None);
        var third = await handler.Handle(new CreateProjectCommand { UserId = userId, Name = "Work" }, CancellationToken.None);
        var fourth = await handler.Handle(new CreateProjectCommand { UserId = userId, Name = "Personal" }, CancellationToken.None);
        var fifth = await handler.Handle(new CreateProjectCommand { UserId = userId, Name = "Side project" }, CancellationToken.None);

        // Assert
        Assert.Equal("orange", first.Color);
        Assert.Equal("blue", second.Color);
        Assert.Equal("green", third.Color);
        Assert.Equal("gray", fourth.Color);
        Assert.Equal("orange", fifth.Color);
    }

    [Fact]
    public async Task Handle_WithBlankName_ThrowsArgumentException()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var handler = new CreateProjectCommandHandler(db, new MetricsRecorder(db));

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.Handle(new CreateProjectCommand { UserId = Guid.NewGuid(), Name = "   " }, CancellationToken.None));
    }
}
