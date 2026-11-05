using Bisheb.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Projects;

public class RenameProjectCommandHandler : IRequestHandler<RenameProjectCommand>
{
    private readonly BishebDbContext _db;

    public RenameProjectCommandHandler(BishebDbContext db)
    {
        _db = db;
    }

    public async Task Handle(RenameProjectCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Name is required.", nameof(request.Name));
        }

        var project = await _db.Projects.SingleOrDefaultAsync(p => p.Id == request.ProjectId && p.UserId == request.UserId, cancellationToken)
            ?? throw new ProjectNotFoundException(request.ProjectId);

        project.Name = request.Name.Trim();
        await _db.SaveChangesAsync(cancellationToken);
    }
}
