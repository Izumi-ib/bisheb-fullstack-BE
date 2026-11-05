using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Auth;
using Bisheb.Infrastructure.Metrics;
using Xunit;

namespace Bisheb.Tests.Unit;

public class SignInCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithCorrectCredentials_ReturnsUser()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        db.Users.Add(new User
        {
            Email = "user@example.com",
            FullName = "Some User",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct-horse"),
        });
        await db.SaveChangesAsync();
        var handler = new SignInCommandHandler(db, new MetricsRecorder(db));

        // Act
        var result = await handler.Handle(new SignInCommand { Email = "user@example.com", Password = "correct-horse" }, CancellationToken.None);

        // Assert
        Assert.Equal("user@example.com", result.Email);
        Assert.Equal("Some User", result.FullName);
        Assert.Single(db.MetricEvents, e => e.Type == MetricEventType.LoginSucceeded && e.UserId == result.Id);
    }

    [Fact]
    public async Task Handle_WithWrongPassword_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        db.Users.Add(new User
        {
            Email = "user@example.com",
            FullName = "Some User",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct-horse"),
        });
        await db.SaveChangesAsync();
        var handler = new SignInCommandHandler(db, new MetricsRecorder(db));

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.Handle(new SignInCommand { Email = "user@example.com", Password = "wrong-password" }, CancellationToken.None));
        Assert.Single(db.MetricEvents, e => e.Type == MetricEventType.LoginFailed);
    }

    [Fact]
    public async Task Handle_WithUnknownEmail_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var handler = new SignInCommandHandler(db, new MetricsRecorder(db));

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.Handle(new SignInCommand { Email = "nobody@example.com", Password = "whatever1" }, CancellationToken.None));
    }
}
