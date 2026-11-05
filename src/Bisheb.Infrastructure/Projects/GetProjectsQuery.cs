using MediatR;

namespace Bisheb.Infrastructure.Projects;

public class GetProjectsQuery : IRequest<List<ProjectSummary>>
{
    public Guid UserId { get; set; }
}
