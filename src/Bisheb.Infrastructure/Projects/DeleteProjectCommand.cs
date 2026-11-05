using MediatR;

namespace Bisheb.Infrastructure.Projects;

public class DeleteProjectCommand : IRequest
{
    public Guid ProjectId { get; set; }
    public Guid UserId { get; set; }
}
