namespace Bisheb.Infrastructure.Auth;

public record UserSummary(Guid Id, string Email, string FullName, bool IsAdmin);
