using MediatR;

namespace Bisheb.Infrastructure.Tasks;

public class SetTaskDoneCommand : IRequest
{
    public Guid TaskId { get; set; }
    public Guid UserId { get; set; }
    public bool IsDone { get; set; }
}
