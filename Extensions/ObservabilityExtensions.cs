using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json;

namespace goro3.Extensions;

/// <summary>
/// Extension methods for configuring observability (logging, health checks, tracing).
/// </summary>
public static class ObservabilityExtensions
{
    /// <summary>
    /// Adds observability services including health checks and OpenTelemetry.
    /// </summary>
    public static IServiceCollection AddObservability(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Health checks
        services.AddHealthChecks();
        // TODO: Add database health check if using EF Core:
        // .AddDbContextCheck<AppDbContext>();

        // OpenTelemetry (uncomment when packages are added)
        // services.AddOpenTelemetry()
        //     .WithTracing(builder => builder
        //         .AddAspNetCoreInstrumentation()
        //         .AddHttpClientInstrumentation()
        //         .AddOtlpExporter())
        //     .WithMetrics(builder => builder
        //         .AddAspNetCoreInstrumentation()
        //         .AddHttpClientInstrumentation());

        return services;
    }

    /// <summary>
    /// Maps observability endpoints (health checks).
    /// </summary>
    public static WebApplication MapObservability(this WebApplication app)
    {
        // Liveness probe - is the process alive?
        app.MapHealthChecks("/healthz", new HealthCheckOptions
        {
            Predicate = _ => false, // No dependency checks
            ResponseWriter = WriteHealthResponse
        });

        // Readiness probe - is the service ready to accept traffic?
        app.MapHealthChecks("/ready", new HealthCheckOptions
        {
            ResponseWriter = WriteHealthResponse
        });

        return app;
    }

    private static async Task WriteHealthResponse(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json";

        var response = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description,
                duration = e.Value.Duration.TotalMilliseconds
            })
        };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
    }
}