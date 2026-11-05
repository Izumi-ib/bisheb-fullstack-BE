using MediatR;

namespace Bisheb.Infrastructure.Tasks;

public class ScheduleTaskCommand : IRequest
{
    public Guid TaskId { get; set; }
    public Guid UserId { get; set; }
    public DateTime ScheduledStart { get; set; }
    public int? EstimatedDurationMinutes { get; set; }
}
