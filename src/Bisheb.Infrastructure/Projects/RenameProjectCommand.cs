using MediatR;

namespace Bisheb.Infrastructure.Projects;

public class RenameProjectCommand : IRequest
{
    public Guid ProjectId { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
}
