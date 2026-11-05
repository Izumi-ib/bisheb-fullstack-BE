namespace Bisheb.Infrastructure.Projects;

public class ProjectNotFoundException : Exception
{
    public ProjectNotFoundException(Guid projectId) : base($"Project '{projectId}' was not found.")
    {
    }
}
