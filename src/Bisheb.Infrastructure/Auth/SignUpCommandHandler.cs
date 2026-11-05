using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Metrics;
using Bisheb.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Auth;

public class SignUpCommandHandler : IRequestHandler<SignUpCommand, UserSummary>
{
    private readonly BishebDbContext _db;
    private readonly IMetricsRecorder _metrics;

    public SignUpCommandHandler(BishebDbContext db, IMetricsRecorder metrics)
    {
        _db = db;
        _metrics = metrics;
    }

    public async Task<UserSummary> Handle(SignUpCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            await _metrics.RecordAsync(MetricEventType.SignUpFailed, null, cancellationToken);
            throw new ArgumentException("Email is required.", nameof(request.Email));
        }

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
        {
            await _metrics.RecordAsync(MetricEventType.SignUpFailed, null, cancellationToken);
            throw new ArgumentException("Password must be at least 8 characters.", nameof(request.Password));
        }

        var email = request.Email.Trim().ToLowerInvariant();
        var emailTaken = await _db.Users.AnyAsync(u => u.Email == email, cancellationToken);
        if (emailTaken)
        {
            await _metrics.RecordAsync(MetricEventType.SignUpFailed, null, cancellationToken);
            throw new InvalidOperationException("Email is already registered.");
        }

        var user = new User
        {
            Email = email,
            FullName = request.FullName.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        await _metrics.RecordAsync(MetricEventType.SignUp, user.Id, cancellationToken);
        return new UserSummary(user.Id, user.Email, user.FullName, user.IsAdmin);
    }
}
