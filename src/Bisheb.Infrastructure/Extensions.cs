using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Bisheb.Infrastructure;

public static class Extensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddMediatR(typeof(Extensions));

        return services;
    }
}
