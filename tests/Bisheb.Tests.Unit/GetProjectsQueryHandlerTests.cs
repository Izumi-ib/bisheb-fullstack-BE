using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Projects;
using Xunit;

namespace Bisheb.Tests.Unit;

public class GetProjectsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsOnlyProjectsForTheRequestedUser()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        db.Projects.AddRange(
            new Project { UserId = userId, Name = "Diploma", Color = "orange" },
            new Project { UserId = otherUserId, Name = "Not mine", Color = "blue" });
        await db.SaveChangesAsync();
        var handler = new GetProjectsQueryHandler(db);

        // Act
        var result = await handler.Handle(new GetProjectsQuery { UserId = userId }, CancellationToken.None);

        // Assert
        Assert.Single(result);
        Assert.Equal("Diploma", result[0].Name);
    }
}
