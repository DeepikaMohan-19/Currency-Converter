using Asp.Versioning.Builder;

namespace CurrencyConverter.Api.Endpoints;

public static class HealthEndpoints
{
    public static void MapHealth(this IEndpointRouteBuilder app, ApiVersionSet vset)
    {
        var g = app.MapGroup("/v{version:apiVersion}").WithApiVersionSet(vset).WithOpenApi();
        g.MapGet("/health/live", () => Results.Ok(new { status = "ok" })).AllowAnonymous();
        g.MapGet("/health/ready", () => Results.Ok(new { status = "ready" })).RequireAuthorization("admin");
    }
}
