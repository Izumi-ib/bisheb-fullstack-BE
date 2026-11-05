using Bisheb.Core.Entities;
using Bisheb.Infrastructure.Metrics;
using Bisheb.Persistence;
using MediatR;

namespace Bisheb.Infrastructure.Events;

public class CreateEventCommandHandler : IRequestHandler<CreateEventCommand, Guid>
{
    private readonly BishebDbContext _db;
    private readonly IMetricsRecorder _metrics;

    public CreateEventCommandHandler(BishebDbContext db, IMetricsRecorder metrics)
    {
        _db = db;
        _metrics = metrics;
    }

    public async Task<Guid> Handle(CreateEventCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ArgumentException("Title is required.", nameof(request.Title));
        }

        if (request.End <= request.Start)
        {
            throw new ArgumentException("End must be after start.", nameof(request.End));
        }

        var eventItem = new EventItem
        {
            UserId = request.UserId,
            Title = request.Title.Trim(),
            Start = request.Start,
            End = request.End,
        };

        _db.Events.Add(eventItem);
        await _db.SaveChangesAsync(cancellationToken);

        await _metrics.RecordAsync(MetricEventType.EventCreated, request.UserId, cancellationToken);
        return eventItem.Id;
    }
}
