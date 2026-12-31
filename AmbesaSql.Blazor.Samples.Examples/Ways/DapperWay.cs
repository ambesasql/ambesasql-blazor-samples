using AmbesaSql.Blazor.Samples.Examples.Console;
using AmbesaSql.Blazor.Samples.Examples.Model;
using AmbesaSql.Dapper;
using AmbesaSql.Data;
using Dapper;

namespace AmbesaSql.Blazor.Samples.Examples.Ways;

/// <summary>
/// Dapper on the same connection (AmbesaSql.Dapper): QueryAsync&lt;T&gt; for flat rows, ExecuteAsync for writes and QueryNestedAsync&lt;T&gt; for rows with
/// their relations nested, without registering their types. Only the methods Async, on a connection opened with OpenAsync: the synchronous ones, also the Close of a connection Dapper opened, cannot wait in the browser.
/// </summary>
public sealed class DapperWay(AmbesaSqlConnection connection, StatementLog log) : IShopWay
{
    public string Name => "Dapper";

    public Task<IReadOnlyList<Product>> ProductsAsync() =>
        log.RunAsync(Name, "SELECT Id, Sku, Name, Description, Price, Stock FROM Products ORDER BY Name", null,
            async () => (IReadOnlyList<Product>)(await (await OpenAsync()).QueryAsync<Product>("SELECT Id, Sku, Name, Description, Price, Stock FROM Products ORDER BY Name")).ToList(),
            products => StatementLog.Rows(products.Count));

    public Task<long> AddProductAsync(Product product)
    {
        const string SQL = "INSERT INTO Products (Sku, Name, Description, Price, Stock) VALUES (@Sku, @Name, @Description, @Price, @Stock) RETURNING Id";
        return log.RunAsync(Name, SQL, product, async () => await (await OpenAsync()).ExecuteScalarAsync<long>(SQL, product), id => $"Id {id}");
    }

    public Task UpdatePriceAsync(long productId, decimal price)
    {
        const string SQL = "UPDATE Products SET Price = @price WHERE Id = @id";
        object parameters = new { id = productId, price };
        return log.RunAsync(Name, SQL, parameters, async () => await (await OpenAsync()).ExecuteAsync(SQL, parameters), Changed);
    }

    public Task DeleteProductAsync(long productId)
    {
        const string SQL = "DELETE FROM Products WHERE Id = @id";
        object parameters = new { id = productId };
        return log.RunAsync(Name, SQL, parameters, async () => await (await OpenAsync()).ExecuteAsync(SQL, parameters), Changed);
    }

    public Task<IReadOnlyList<Order>> OrdersOfAsync(long customerId)
    {
        const string SQL = "SELECT * FROM Orders WHERE Customer.Id = @customer ORDER BY Id";
        object parameters = new { customer = customerId };
        return log.RunAsync(Name, SQL, parameters, async () => await (await OpenAsync()).QueryNestedAsync<Order>(SQL, parameters), orders => StatementLog.Rows(orders.Count));
    }

    // Dapper opens a closed connection and closes it with Close, which the browser cannot wait for: the connection is opened first with OpenAsync, and Dapper
    // leaves an open one as it is.
    private async Task<AmbesaSqlConnection> OpenAsync()
    {
        if(connection.State != System.Data.ConnectionState.Open)
            await connection.OpenAsync();
        return connection;
    }

    private static string Changed(int count) => count == 1 ? "1 changed" : $"{count} changed";
}
