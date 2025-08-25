using CurrencyConverter.Application.Validation;
using Microsoft.AspNetCore.Http;

public static class ValidationExtensions
{
    public static IResult ToProblem(this ValidationException ex)
        => Results.Problem(
            title: ex.Message,
            statusCode: StatusCodes.Status400BadRequest,
            extensions: new Dictionary<string, object?> { ["code"] = ex.Code });
}
