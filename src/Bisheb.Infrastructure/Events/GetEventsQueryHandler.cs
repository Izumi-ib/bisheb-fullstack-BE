using Bisheb.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Events;

public class GetEventsQueryHandler : IRequestHandler<GetEventsQuery, List<EventSummary>>
{
    private readonly BishebDbContext _db;

    public GetEventsQueryHandler(BishebDbContext db)
    {
        _db = db;
    }

    public async Task<List<EventSummary>> Handle(GetEventsQuery request, CancellationToken cancellationToken)
    {
        return await _db.Events
            .Where(e => e.UserId == request.UserId)
            .OrderBy(e => e.Start)
            .Select(e => new EventSummary(e.Id, e.Title, e.Start, e.End))
            .ToListAsync(cancellationToken);
    }
}
