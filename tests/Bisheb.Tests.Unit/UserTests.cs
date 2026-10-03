using Bisheb.Core.Entities;
using Xunit;

namespace Bisheb.Tests.Unit;

public class UserTests
{
    [Fact]
    public void CreateUser_ShouldInitializeWithDefaults()
    {
        // Arrange & Act
        var user = new User
        {
            Email = "test@example.com",
            FullName = "Test User",
            PasswordHash = "hash123"
        };

        // Assert
        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal("test@example.com", user.Email);
        Assert.Equal("Test User", user.FullName);
        Assert.True(user.IsActive);
    }

    [Fact]
    public void User_CreatedAt_ShouldBeSet()
    {
        // Arrange & Act
        var user = new User { Email = "test@example.com" };

        // Assert
        Assert.NotEqual(DateTime.MinValue, user.CreatedAt);
        Assert.True(user.CreatedAt <= DateTime.UtcNow);
    }
}
