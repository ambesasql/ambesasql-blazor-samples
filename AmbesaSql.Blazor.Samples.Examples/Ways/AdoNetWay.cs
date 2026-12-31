using System.Data.Common;
using System.Text.Json;
using AmbesaSql.Blazor.Samples.Examples.Console;
using AmbesaSql.Blazor.Samples.Examples.Model;
using AmbesaSql.Data;

namespace AmbesaSql.Blazor.Samples.Examples.Ways;

/// <summary>
/// ADO.NET (AmbesaSql.Data with AmbesaSql.Data.Embedded): the connection of AddAmbesaSqlDataSource("Database=Shop"), on the engine of AddAmbesaSql, with
/// commands, parameters and a reader, only with the methods Async, which are the only ones the browser can wait for. A relation arrives as its JSON text.
/// </summary>
public sealed class AdoNetWay(AmbesaSqlConnection connection, StatementLog log) : IShopWay
{
    private static readonly JsonSerializerOptions Reading = new JsonSerializerOptions(JsonSerializerDefaults.Web);

    public string Name => "ADO.NET";

    public Task<IReadOnlyList<Product>> ProductsAsync() =>
        RunAsync("SELECT Id, Sku, Name, Description, Price, Stock FROM Products ORDER BY Name", null, async command =>
        {
            List<Product> products = [];
            await using DbDataReader reader = await command.ExecuteReaderAsync();
            while(await reader.ReadAsync())
                products.Add(new Product
                {
                    Id = reader.GetInt64(0), Sku = reader.GetString(1), Name = reader.GetString(2), Description = reader.GetString(3),
                    Price = reader.GetDecimal(4), Stock = reader.GetInt64(5)
                });
            return (IReadOnlyList<Product>)products;
        }, products => StatementLog.Rows(products.Count));

    public Task<long> AddProductAsync(Product product) =>
        RunAsync("INSERT INTO Products (Sku, Name, Description, Price, Stock) VALUES (@sku, @name, @description, @price, @stock) RETURNING Id",
            new { sku = product.Sku, name = product.Name, description = product.Description, price = product.Price, stock = product.Stock },
            async command => Convert.ToInt64(await command.ExecuteScalarAsync(), System.Globalization.CultureInfo.InvariantCulture), id => $"Id {id}");

    public Task UpdatePriceAsync(long productId, decimal price) =>
        RunAsync("UPDATE Products SET Price = @price WHERE Id = @id", new { id = productId, price }, command => command.ExecuteNonQueryAsync(), Changed);

    public Task DeleteProductAsync(long productId) =>
        RunAsync("DELETE FROM Products WHERE Id = @id", new { id = productId }, command => command.ExecuteNonQueryAsync(), Changed);

    public Task<IReadOnlyList<Order>> OrdersOfAsync(long customerId) =>
        RunAsync("SELECT Id, Customer, Status, Lines, Total FROM Orders WHERE Customer.Id = @customer ORDER BY Id", new { customer = customerId }, async command =>
        {
            List<Order> orders = [];
            await using DbDataReader reader = await command.ExecuteReaderAsync();
            while(await reader.ReadAsync())
                orders.Add(new Order
                {
                    Id = reader.GetInt64(0), Customer = JsonSerializer.Deserialize<Customer>(reader.GetString(1), Reading), Status = reader.GetString(2),
                    Lines = JsonSerializer.Deserialize<List<OrderLine>>(reader.GetString(3), Reading) ?? [], Total = reader.GetDecimal(4)
                });
            return (IReadOnlyList<Order>)orders;
        }, orders => StatementLog.Rows(orders.Count));

    private static string Changed(int count) => count == 1 ? "1 changed" : $"{count} changed";

    private Task<T> RunAsync<T>(string sql, object? parameters, Func<DbCommand, Task<T>> run, Func<T, string> outcome) =>
        log.RunAsync(Name, sql, parameters, async () =>
        {
            if(connection.State != System.Data.ConnectionState.Open)
                await connection.OpenAsync();
            await using DbCommand command = connection.CreateCommand();
            command.CommandText = sql;
            foreach(System.Reflection.PropertyInfo property in parameters?.GetType().GetProperties() ?? [])
            {
                DbParameter parameter = command.CreateParameter();
                parameter.ParameterName = "@" + property.Name;
                parameter.Value = property.GetValue(parameters) ?? DBNull.Value;
                command.Parameters.Add(parameter);
            }
            return await run(command);
        }, outcome);
}
