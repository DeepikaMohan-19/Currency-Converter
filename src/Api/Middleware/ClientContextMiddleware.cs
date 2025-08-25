using System.Diagnostics;

namespace CurrencyConverter.Api.Middleware;

public sealed class ClientContextMiddleware(RequestDelegate next, ILogger<ClientContextMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        var clientId = context.User?.FindFirst("client_id")?.Value
            ?? context.Request.Headers["X-Client-Id"].FirstOrDefault() ?? "anonymous";
        context.Items["ClientId"] = clientId;
        try
        {
            await next(context);
        }
        finally
        {
            sw.Stop();
            logger.LogInformation("{ip} {clientId} {method} {path} -> {status} in {elapsed}ms",
                context.Connection.RemoteIpAddress?.ToString(), clientId,
                context.Request.Method, context.Request.Path,
                context.Response.StatusCode, sw.ElapsedMilliseconds);
        }
    }
}
