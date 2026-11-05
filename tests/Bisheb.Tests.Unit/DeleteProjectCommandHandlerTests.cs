using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Projects;
using Xunit;

namespace Bisheb.Tests.Unit;

public class DeleteProjectCommandHandlerTests
{
    [Fact]
    public async Task Handle_DeletesOwnedProjectAndClearsItFromTasks()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var userId = Guid.NewGuid();
        var project = new Project { UserId = userId, Name = "Diploma", Color = "orange" };
        db.Projects.Add(project);
        var task = new TaskItem { UserId = userId, Title = "Write ADR-001", ProjectId = project.Id };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        var handler = new DeleteProjectCommandHandler(db);

        // Act
        await handler.Handle(new DeleteProjectCommand { ProjectId = project.Id, UserId = userId }, CancellationToken.None);

        // Assert
        Assert.Empty(db.Projects);
        Assert.Null(db.Tasks.Single(t => t.Id == task.Id).ProjectId);
    }

    [Fact]
    public async Task Handle_WithAnotherUsersProject_ThrowsProjectNotFoundException()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var project = new Project { UserId = Guid.NewGuid(), Name = "Not yours", Color = "orange" };
        db.Projects.Add(project);
        await db.SaveChangesAsync();
        var handler = new DeleteProjectCommandHandler(db);

        // Act & Assert
        await Assert.ThrowsAsync<ProjectNotFoundException>(
            () => handler.Handle(new DeleteProjectCommand { ProjectId = project.Id, UserId = Guid.NewGuid() }, CancellationToken.None));
    }
}
