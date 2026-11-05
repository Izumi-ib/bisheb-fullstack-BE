using Bisheb.Core.Entities;
using MediatR;

namespace Bisheb.Infrastructure.Tasks;

public class CreateTaskCommand : IRequest<Guid>
{
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public Guid? ProjectId { get; set; }
    public int? EstimatedDurationMinutes { get; set; }
    public DateTime? ScheduledStart { get; set; }
}
