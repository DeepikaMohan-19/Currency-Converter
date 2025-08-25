using System.Text.RegularExpressions;
using CurrencyConverter.Contracts.Errors;

namespace CurrencyConverter.Application.Validation;

public static class CurrencyValidator
{
    private static readonly Regex Iso4217 = new("^[A-Z]{3}$", RegexOptions.Compiled);
    private static readonly HashSet<string> Excluded = ["TRY","PLN","THB","MXN"];

    public static void EnsureValid(string ccy)
    {
        if (string.IsNullOrWhiteSpace(ccy) || !Iso4217.IsMatch(ccy))
            throw new ValidationException(ErrorCodes.InvalidCurrency, $"Invalid currency: {ccy}");
        if (Excluded.Contains(ccy))
            throw new ValidationException(ErrorCodes.ExcludedCurrency, $"Currency excluded by policy: {ccy}");
    }

    public static void EnsureValidPair(string @base, string to)
    {
        EnsureValid(@base); EnsureValid(to);
        if (@base == to) throw new ValidationException(ErrorCodes.BadRequest, "Base and target currencies must differ.");
    }
}

public sealed class ValidationException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}
