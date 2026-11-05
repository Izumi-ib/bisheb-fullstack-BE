using MediatR;

namespace Bisheb.Infrastructure.Projects;

public class CreateProjectCommand : IRequest<ProjectSummary>
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
}
