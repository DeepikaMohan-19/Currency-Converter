using CurrencyConverter.Application.Validation;

namespace CurrencyConverter.Api.Middleware;

public static class ProblemDetailsExtensions
{
    public static IServiceCollection AddProblemDetailsEx(this IServiceCollection services)
    {
        services.AddProblemDetails(o =>
        {
            o.CustomizeProblemDetails = ctx =>
            {
                ctx.ProblemDetails.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;
            };
        });
        return services;
    }

    public static IResult MapException(this Exception ex) => ex switch
    {
        ValidationException ve => Results.Problem(
            title: ve.Message,
            statusCode: StatusCodes.Status400BadRequest,
            extensions: new Dictionary<string, object?> { ["code"] = ve.Code }
        ),
        _ => Results.Problem(
            title: ex.Message,
            statusCode: StatusCodes.Status500InternalServerError
        )
    };
}
