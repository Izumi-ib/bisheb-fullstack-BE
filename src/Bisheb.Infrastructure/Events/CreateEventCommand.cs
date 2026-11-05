using MediatR;

namespace Bisheb.Infrastructure.Events;

public class CreateEventCommand : IRequest<Guid>
{
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
}
