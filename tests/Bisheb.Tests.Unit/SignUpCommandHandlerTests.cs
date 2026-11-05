using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Auth;
using Bisheb.Infrastructure.Metrics;
using Xunit;

namespace Bisheb.Tests.Unit;

public class SignUpCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithValidInput_CreatesUserWithHashedPassword()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var handler = new SignUpCommandHandler(db, new MetricsRecorder(db));
        var command = new SignUpCommand { Email = "Test@Example.com", Password = "correct-horse", FullName = "Test User" };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal("test@example.com", result.Email);
        Assert.Equal("Test User", result.FullName);
        var saved = db.Users.Single(u => u.Id == result.Id);
        Assert.NotEqual("correct-horse", saved.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("correct-horse", saved.PasswordHash));
        Assert.Single(db.MetricEvents, e => e.Type == MetricEventType.SignUp && e.UserId == result.Id);
    }

    [Fact]
    public async Task Handle_WithDuplicateEmail_ThrowsInvalidOperationException()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var handler = new SignUpCommandHandler(db, new MetricsRecorder(db));
        await handler.Handle(new SignUpCommand { Email = "dup@example.com", Password = "password1", FullName = "First" }, CancellationToken.None);
        var command = new SignUpCommand { Email = "dup@example.com", Password = "password2", FullName = "Second" };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithShortPassword_ThrowsArgumentException()
    {
        // Arrange
        using var db = TestDbContextFactory.CreateInMemoryDbContext();
        var handler = new SignUpCommandHandler(db, new MetricsRecorder(db));
        var command = new SignUpCommand { Email = "short@example.com", Password = "short", FullName = "Short" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(command, CancellationToken.None));
    }
}
