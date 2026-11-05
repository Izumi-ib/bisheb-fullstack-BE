using Bisheb.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Projects;

public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand>
{
    private readonly BishebDbContext _db;

    public DeleteProjectCommandHandler(BishebDbContext db)
    {
        _db = db;
    }

    public async Task Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _db.Projects.SingleOrDefaultAsync(p => p.Id == request.ProjectId && p.UserId == request.UserId, cancellationToken)
            ?? throw new ProjectNotFoundException(request.ProjectId);

        // Tasks referencing this project have ProjectId set to null automatically
        // (OnDelete(DeleteBehavior.SetNull) in BishebDbContext) — they aren't deleted.
        _db.Projects.Remove(project);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
