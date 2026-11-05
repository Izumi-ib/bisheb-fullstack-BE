namespace Bisheb.Core.Entities;

public class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsDone { get; set; }
    public DateTime? DueDate { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public Guid? ProjectId { get; set; }
    public int? EstimatedDurationMinutes { get; set; }

    // Time blocking: when set, the task is placed on the calendar at this exact
    // start time (for EstimatedDurationMinutes, default 30 if not given), instead
    // of only showing as a due-date marker.
    public DateTime? ScheduledStart { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
