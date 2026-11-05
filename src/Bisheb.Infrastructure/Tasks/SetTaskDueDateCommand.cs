using MediatR;

namespace Bisheb.Infrastructure.Tasks;

public class SetTaskDueDateCommand : IRequest
{
    public Guid TaskId { get; set; }
    public Guid UserId { get; set; }
    public DateTime DueDate { get; set; }
}
