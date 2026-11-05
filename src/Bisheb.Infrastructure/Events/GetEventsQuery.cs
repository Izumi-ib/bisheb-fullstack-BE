using MediatR;

namespace Bisheb.Infrastructure.Events;

public class GetEventsQuery : IRequest<List<EventSummary>>
{
    public Guid UserId { get; set; }
}

public record EventSummary(Guid Id, string Title, DateTime Start, DateTime End);
