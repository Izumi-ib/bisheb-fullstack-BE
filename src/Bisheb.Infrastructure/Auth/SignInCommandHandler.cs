using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Metrics;
using Bisheb.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Auth;

public class SignInCommandHandler : IRequestHandler<SignInCommand, UserSummary>
{
    private readonly BishebDbContext _db;
    private readonly IMetricsRecorder _metrics;

    public SignInCommandHandler(BishebDbContext db, IMetricsRecorder metrics)
    {
        _db = db;
        _metrics = metrics;
    }

    public async Task<UserSummary> Handle(SignInCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.SingleOrDefaultAsync(u => u.Email == email, cancellationToken);

        if (user is null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            await _metrics.RecordAsync(MetricEventType.LoginFailed, user?.Id, cancellationToken);
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        await _metrics.RecordAsync(MetricEventType.LoginSucceeded, user.Id, cancellationToken);
        return new UserSummary(user.Id, user.Email, user.FullName, user.IsAdmin);
    }
}
