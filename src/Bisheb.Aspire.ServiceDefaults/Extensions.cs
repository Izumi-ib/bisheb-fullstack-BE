using Microsoft.Extensions.Diagnostics.HealthChecks;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace Bisheb.Aspire.ServiceDefaults;

public static class Extensions
{
    public static IServiceCollection AddServiceDefaults(this IServiceCollection services)
    {
        services.AddServiceDiscovery();

        services.ConfigureHttpClientDefaults(http =>
        {
            http.AddStandardResilienceHandler();
        });

        return services;
    }

    public static IHostBuilder AddServiceDefaults(this IHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.AddServiceDefaults();

            services.AddOpenTelemetry()
                .WithTracing(tracing =>
                {
                    tracing.AddAspNetCoreInstrumentation()
                           .AddHttpClientInstrumentation();
                })
                .WithMetrics(metrics =>
                {
                    metrics.AddAspNetCoreInstrumentation()
                           .AddHttpClientInstrumentation();
                })
                .WithLogging(logging =>
                {
                    logging.AddOtlpExporter();
                });

            services.AddHealthChecks();
        });

        return builder;
    }
}
