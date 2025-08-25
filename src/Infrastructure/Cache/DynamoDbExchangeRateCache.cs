using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;

namespace CurrencyConverter.Infrastructure.Cache;

public sealed class DynamoDbExchangeRateCache(IAmazonDynamoDB ddb, string tableName) : IExchangeRateCache
{
    private readonly Table _table = Table.LoadTable(ddb, tableName);

    public async Task<(bool Hit, T? Value)> TryGetAsync<T>(string key, CancellationToken ct)
    {
        var doc = await _table.GetItemAsync(key, cancellationToken: ct);
        if (doc is null) return (false, default);
        return (true, System.Text.Json.JsonSerializer.Deserialize<T>(doc["v"].AsString()));
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct)
    {
        var doc = new Document
        {
            ["pk"] = key,
            ["v"] = System.Text.Json.JsonSerializer.Serialize(value),
            ["ttl"] = DateTimeOffset.UtcNow.Add(ttl).ToUnixTimeSeconds()
        };
        await _table.PutItemAsync(doc, cancellationToken: ct);
    }
}
