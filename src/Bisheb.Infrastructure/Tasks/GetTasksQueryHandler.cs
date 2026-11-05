using Bisheb.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Tasks;

public class GetTasksQueryHandler : IRequestHandler<GetTasksQuery, List<TaskSummary>>
{
    private readonly BishebDbContext _db;

    public GetTasksQueryHandler(BishebDbContext db)
    {
        _db = db;
    }

    public async Task<List<TaskSummary>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
    {
        return await _db.Tasks
            .Where(t => t.UserId == request.UserId)
            .OrderBy(t => t.CreatedAt)
            .Select(t => new TaskSummary(
                t.Id,
                t.Title,
                t.IsDone,
                t.DueDate,
                t.Priority,
                t.ProjectId,
                t.EstimatedDurationMinutes,
                t.ScheduledStart))
            .ToListAsync(cancellationToken);
    }
}
