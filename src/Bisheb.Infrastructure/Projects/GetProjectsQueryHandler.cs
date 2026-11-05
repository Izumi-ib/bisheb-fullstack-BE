using Bisheb.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Projects;

public class GetProjectsQueryHandler : IRequestHandler<GetProjectsQuery, List<ProjectSummary>>
{
    private readonly BishebDbContext _db;

    public GetProjectsQueryHandler(BishebDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProjectSummary>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
    {
        return await _db.Projects
            .Where(p => p.UserId == request.UserId)
            .OrderBy(p => p.CreatedAt)
            .Select(p => new ProjectSummary(p.Id, p.Name, p.Color))
            .ToListAsync(cancellationToken);
    }
}
