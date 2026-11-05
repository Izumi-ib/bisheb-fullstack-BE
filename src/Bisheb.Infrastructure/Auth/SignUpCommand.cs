using MediatR;

namespace Bisheb.Infrastructure.Auth;

public class SignUpCommand : IRequest<UserSummary>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
}
