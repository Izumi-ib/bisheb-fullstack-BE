using Bisheb.Core.Entities;
using MediatR;

namespace Bisheb.Infrastructure.Tasks;

public class GetTasksQuery : IRequest<List<TaskSummary>>
{
    public Guid UserId { get; set; }
}

public record TaskSummary(
    Guid Id,
    string Title,
    bool IsDone,
    DateTime? DueDate,
    TaskPriority Priority,
    Guid? ProjectId,
    int? EstimatedDurationMinutes,
    DateTime? ScheduledStart);
