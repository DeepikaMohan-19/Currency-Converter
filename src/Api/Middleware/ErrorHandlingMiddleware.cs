using CurrencyConverter.Application.Validation;

namespace CurrencyConverter.Api.Middleware
{
    public sealed class ErrorHandlingMiddleware(RequestDelegate next)
    {
        public async Task Invoke(HttpContext ctx)
        {
            try
            {
                await next(ctx);
            }
            catch (ValidationException vex)
            {
                await Results.Problem(
                    title: vex.Message,
                    statusCode: StatusCodes.Status400BadRequest,
                    extensions: new Dictionary<string, object?> { ["code"] = vex.Code }
                ).ExecuteAsync(ctx);
            }
            catch (Exception ex)
            {
                await Results.Problem(
                    title: "Unexpected error",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError
                ).ExecuteAsync(ctx);
            }
        }
    }
}
