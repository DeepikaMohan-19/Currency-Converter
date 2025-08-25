using Asp.Versioning.Builder;
using CurrencyConverter.Application.Abstractions;
using CurrencyConverter.Application.DTOs;

namespace CurrencyConverter.Api.Endpoints;

public static class ExchangeEndpoints
{
    public static void MapExchange(this IEndpointRouteBuilder app, ApiVersionSet vset)
    {
        var g = app.MapGroup("/v{version:apiVersion}")
            .WithApiVersionSet(vset)
            .RequireAuthorization("reader")
            .WithOpenApi();

        g.MapGet("/rates/latest", async (string baseCcy, IExchangeService svc, CancellationToken ct)
            => Results.Ok(await svc.Latest(baseCcy.ToUpperInvariant(), ct)))
            .WithSummary("Retrieve latest exchange rates for a base currency");

        g.MapPost("/convert", async (ConvertRequest req, IExchangeService svc, CancellationToken ct)
            => Results.Ok(await svc.Convert(req.Base.ToUpperInvariant(), req.To.ToUpperInvariant(), req.Amount, ct)))
            .WithSummary("Convert amount from base to target currency");

        g.MapGet("/rates/history", async (string baseCcy, DateOnly from, DateOnly to, int page, int pageSize, IExchangeService svc, CancellationToken ct)
            => Results.Ok(await svc.History(baseCcy.ToUpperInvariant(), from, to, page, pageSize, ct)))
            .WithSummary("Historical exchange rates with pagination");
    }
}
