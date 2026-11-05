using MediatR;

namespace Bisheb.Infrastructure.Auth;

public class GetCurrentUserQuery : IRequest<UserSummary?>
{
    public Guid UserId { get; set; }
}
