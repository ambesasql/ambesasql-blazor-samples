using System.Text.Json;
using AmbesaSql.Blazor.Samples.Examples.Console;
using AmbesaSql.Blazor.Samples.Examples.Model;
using AmbesaSql.Entities.Interfaces.SQL;
using AmbesaSql.Entities.Sql;

namespace AmbesaSql.Blazor.Samples.Examples.Ways;

/// <summary>
/// The engine directly (ISqlExecutor of AddAmbesaSql): each call is a script that chooses the database with USE and runs its statement, with its parameters;
/// a SELECT gives its rows as JSON, with the related rows nested, which the class of the application reads as they are.
/// </summary>
public sealed class EngineWay(ISqlExecutor sql, StatementLog log) : IShopWay
{
    private static readonly JsonSerializerOptions Reading = new JsonSerializerOptions(JsonSerializerDefaults.Web);

    public string Name => "Engine";

    public async Task<IReadOnlyList<Product>> ProductsAsync() =>
        RowsOf<Product>(await RunAsync("USE Shop\nSELECT Id, Sku, Name, Description, Price, Stock FROM Products ORDER BY Name", null));

    public async Task<long> AddProductAsync(Product product)
    {
        SqlStatementResult added = await RunAsync("USE Shop\nINSERT INTO Products (Sku, Name, Description, Price, Stock) VALUES (@sku, @name, @description, @price, @stock) RETURNING Id",
            new { sku = product.Sku, name = product.Name, description = product.Description, price = product.Price, stock = product.Stock });
        using JsonDocument rows = JsonDocument.Parse(added.RowsJson!);
        return rows.RootElement[0].GetProperty("id").GetInt64();
    }

    public Task UpdatePriceAsync(long productId, decimal price) =>
        RunAsync("USE Shop\nUPDATE Products SET Price = @price WHERE Id = @id", new { id = productId, price });

    public Task DeleteProductAsync(long productId) => RunAsync("USE Shop\nDELETE FROM Products WHERE Id = @id", new { id = productId });

    public async Task<IReadOnlyList<Order>> OrdersOfAsync(long customerId) =>
        RowsOf<Order>(await RunAsync("USE Shop\nSELECT * FROM Orders WHERE Customer.Id = @customer ORDER BY Id", new { customer = customerId }));

    // The script gives one result per statement: the last one is the statement of the example; a failed one is thrown as its exception.
    private Task<SqlStatementResult> RunAsync(string script, object? parameters) =>
        log.RunAsync(Name, script, parameters, async () =>
        {
            IReadOnlyList<SqlStatementResult> results = await sql.ExecuteAsync(script, parameters);
            SqlStatementResult? failed = results.FirstOrDefault(result => !result.Succeeded);
            return failed is null ? results[^1] : throw new InvalidOperationException(failed.Message);
        }, result => result.RowsJson is null ? result.Message : StatementLog.Rows(JsonDocument.Parse(result.RowsJson).RootElement.GetArrayLength()));

    private static List<T> RowsOf<T>(SqlStatementResult result) => JsonSerializer.Deserialize<List<T>>(result.RowsJson ?? "[]", Reading) ?? [];
}
