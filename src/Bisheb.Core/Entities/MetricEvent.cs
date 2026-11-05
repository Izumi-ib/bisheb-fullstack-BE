namespace Bisheb.Core.Entities;

public enum MetricEventType
{
    SignUp,
    SignUpFailed,
    LoginSucceeded,
    LoginFailed,
    TaskCreated,
    TaskCompleted,
    ProjectCreated,
    EventCreated,
    TaskScheduled,
}

// Analytics events, not domain state — fed by the Playwright demo bots and
// real usage alike. Short-lived on purpose (see MetricsRetentionJob): this is
// a rolling window for a presentation, not a permanent audit log.
public class MetricEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public MetricEventType Type { get; set; }
    public Guid? UserId { get; set; }
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}
