using Bisheb.Infrastructure.Metrics;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Bisheb.Infrastructure;

public static class Extensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Extensions).Assembly));
        services.AddScoped<IMetricsRecorder, MetricsRecorder>();

        return services;
    }
}
