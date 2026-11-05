using Bisheb.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Auth;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, UserSummary?>
{
    private readonly BishebDbContext _db;

    public GetCurrentUserQueryHandler(BishebDbContext db)
    {
        _db = db;
    }

    public async Task<UserSummary?> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await _db.Users.SingleOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
        return user is null ? null : new UserSummary(user.Id, user.Email, user.FullName, user.IsAdmin);
    }
}
