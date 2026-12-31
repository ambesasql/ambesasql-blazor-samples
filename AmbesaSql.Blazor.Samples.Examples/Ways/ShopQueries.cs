using System.Text.Json;
using AmbesaSql.Blazor.Samples.Examples.Console;
using AmbesaSql.Blazor.Samples.Examples.Model;
using AmbesaSql.Entities.Interfaces.SQL;
using AmbesaSql.Entities.Sql;

namespace AmbesaSql.Blazor.Samples.Examples.Ways;

/// <summary>
/// What the pages of Blazor alone show beyond the same case, with the engine directly: the customers and their orders (master and detail through the
/// relation), a search of the full-text index, an order created with RETURNING and a sale in a transaction that is all or nothing.
/// </summary>
public sealed class ShopQueries(ISqlExecutor sql, StatementLog log)
{
    private const string WAY = "Engine";
    private static readonly JsonSerializerOptions Reading = new JsonSerializerOptions(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<Customer>> CustomersAsync() =>
        RowsOf<Customer>(await RunAsync("USE Shop\nSELECT * FROM Customers ORDER BY Name", null));

    public async Task<IReadOnlyList<Product>> SearchAsync(string words) =>
        RowsOf<Product>(await RunAsync("USE Shop\nSELECT Id, Sku, Name, Description, Price, Stock FROM Products WHERE CONTAINS((Name, Description), @words) "
            + "ORDER BY CONTAINS_RANK((Name, Description), @words) DESC", new { words }));

    /// <summary>A new order of the customer, its lines with the price of each product now, and what the engine generated read back with RETURNING.</summary>
    public async Task<PlacedOrder> PlaceOrderAsync(long customerId, long productId, int quantity)
    {
        decimal price = RowsOf<Product>(await RunAsync("USE Shop\nSELECT Price FROM Products WHERE Id = @product", new { product = productId })).Single().Price;
        SqlStatementResult placed = await RunAsync("USE Shop\nINSERT INTO Orders (Customer, Lines) VALUES (@customer, @lines) RETURNING Id, Total, Lines.Id AS LineIds",
            new { customer = customerId, lines = new[] { new { Product = productId, Quantity = quantity, Price = price } } });
        return RowsOf<PlacedOrder>(placed).Single();
    }

    /// <summary>A sale in a transaction: the stock goes down and the order is placed, or, when the stock does not reach, nothing at all.</summary>
    public async Task<bool> SellAsync(long customerId, long productId, int quantity)
    {
        bool sold;
        await RunAsync("USE Shop\nBEGIN", null);
        try
        {
            await RunAsync("UPDATE Products SET Stock = Stock - @quantity WHERE Id = @product", new { product = productId, quantity });
            await PlaceOrderAsync(customerId, productId, quantity);
            await RunAsync("COMMIT", null);
            sold = true;
        }
        catch(InvalidOperationException)
        {
            await RunAsync("ROLLBACK", null);
            sold = false;
        }
        return sold;
    }

    public async Task<long> StockOfAsync(long productId)
    {
        SqlStatementResult stock = await RunAsync("USE Shop\nSELECT Stock FROM Products WHERE Id = @product", new { product = productId });
        using JsonDocument rows = JsonDocument.Parse(stock.RowsJson!);
        return rows.RootElement[0].GetProperty("stock").GetInt64();
    }

    private Task<SqlStatementResult> RunAsync(string script, object? parameters) =>
        log.RunAsync(WAY, script, parameters, async () =>
        {
            IReadOnlyList<SqlStatementResult> results = await sql.ExecuteAsync(script, parameters);
            SqlStatementResult? failed = results.FirstOrDefault(result => !result.Succeeded);
            return failed is null ? results[^1] : throw new InvalidOperationException(failed.Message);
        }, result => result.RowsJson is null ? result.Message : StatementLog.Rows(JsonDocument.Parse(result.RowsJson).RootElement.GetArrayLength()));

    private static List<T> RowsOf<T>(SqlStatementResult result) => JsonSerializer.Deserialize<List<T>>(result.RowsJson ?? "[]", Reading) ?? [];
}
