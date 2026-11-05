namespace Bisheb.Core.Entities;

public class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;

    // One of the fixed design-token colors ("orange"/"blue"/"green"/"gray") —
    // no picker UI in v1, assigned round-robin on create. CLAUDE.md: "Projects:
    // name, color" is the whole v1 spec; a real color picker is future work.
    public string Color { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
