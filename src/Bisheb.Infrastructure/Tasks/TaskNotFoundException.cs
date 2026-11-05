namespace Bisheb.Infrastructure.Tasks;

// Covers both "doesn't exist" and "belongs to someone else" — the caller
// shouldn't be able to tell the difference between the two.
public class TaskNotFoundException : Exception
{
    public TaskNotFoundException(Guid taskId) : base($"Task '{taskId}' was not found.")
    {
    }
}
