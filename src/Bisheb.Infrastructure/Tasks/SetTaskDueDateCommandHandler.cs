using Bisheb.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Infrastructure.Tasks;

public class SetTaskDueDateCommandHandler : IRequestHandler<SetTaskDueDateCommand>
{
    private readonly BishebDbContext _db;

    public SetTaskDueDateCommandHandler(BishebDbContext db)
    {
        _db = db;
    }

    public async Task Handle(SetTaskDueDateCommand request, CancellationToken cancellationToken)
    {
        var task = await _db.Tasks.SingleOrDefaultAsync(t => t.Id == request.TaskId && t.UserId == request.UserId, cancellationToken)
            ?? throw new TaskNotFoundException(request.TaskId);

        task.DueDate = request.DueDate;
        await _db.SaveChangesAsync(cancellationToken);
    }
}
