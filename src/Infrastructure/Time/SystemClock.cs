using CurrencyConverter.Application.Abstractions;

namespace CurrencyConverter.Infrastructure.Time;
public sealed class SystemClock : IClock { public DateTimeOffset UtcNow => DateTimeOffset.UtcNow; }
