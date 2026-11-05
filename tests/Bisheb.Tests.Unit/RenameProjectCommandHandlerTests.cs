using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Projects;
using Xunit;

namespace Bisheb.Tests.Unit;

public class RenameProjectCommandHandlerTests
{
    [Fact]
    public async Task Handle_RenamesOwnedProject()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var userId = Guid.NewGuid();
        var project = new Project { UserId = userId, Name = "Old name", Color = "orange" };
        db.Projects.Add(project);
        await db.SaveChangesAsync();
        var handler = new RenameProjectCommandHandler(db);

        // Act
        await handler.Handle(new RenameProjectCommand { ProjectId = project.Id, UserId = userId, Name = "New name" }, CancellationToken.None);

        // Assert
        Assert.Equal("New name", db.Projects.Single(p => p.Id == project.Id).Name);
    }

    [Fact]
    public async Task Handle_WithAnotherUsersProject_ThrowsProjectNotFoundException()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var project = new Project { UserId = Guid.NewGuid(), Name = "Not yours", Color = "orange" };
        db.Projects.Add(project);
        await db.SaveChangesAsync();
        var handler = new RenameProjectCommandHandler(db);

        // Act & Assert
        await Assert.ThrowsAsync<ProjectNotFoundException>(
            () => handler.Handle(new RenameProjectCommand { ProjectId = project.Id, UserId = Guid.NewGuid(), Name = "New name" }, CancellationToken.None));
    }
}
