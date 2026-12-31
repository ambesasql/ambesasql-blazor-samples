using AmbesaSql.Blazor.Samples.Examples.Model;
using AmbesaSql.Blazor.Samples.Examples.Ways;

namespace AmbesaSql.Blazor.Samples.Tests;

/// <summary>
/// The examples of the web of samples in Blazor with the engine, in memory and on disk: the database is made by its steps, the
/// three ways do the same case and give the same, the queries of the pages of Blazor alone give what they say, and the console writes down every statement.
/// One database at a time, as Community allows, so they run one after the other.
/// </summary>
[Collection(nameof(SamplesTests))]
[CollectionDefinition(nameof(SamplesTests), DisableParallelization = true)]
public class SamplesTests
{
    public static TheoryData<string, string> WaysAndStorages => new TheoryData<string, string>
    {
        { "Engine", "memory" }, { "ADO.NET", "memory" }, { "Dapper", "memory" }, { "Engine", "disk" }, { "ADO.NET", "disk" }, { "Dapper", "disk" }
    };

    [Theory]
    [MemberData(nameof(WaysAndStorages))]
    public async Task Each_way_does_the_same_case(string wayName, string storage)
    {
        await using SampleShop shop = await SampleShop.StartAsync(storage);
        IShopWay way = shop.Way(wayName);

        IReadOnlyList<Product> products = await way.ProductsAsync();
        long added = await way.AddProductAsync(new Product { Sku = "CUP-1", Name = "Coffee cup", Description = "A small cup", Price = 4.50m, Stock = 12 });
        await way.UpdatePriceAsync(added, 5.25m);
        decimal priceNow = (await way.ProductsAsync()).Single(product => product.Id == added).Price;
        await way.DeleteProductAsync(added);
        IReadOnlyList<Product> afterwards = await way.ProductsAsync();
        IReadOnlyList<Order> orders = await way.OrdersOfAsync(1);

        Assert.Equal(["Ceramic mug", "Coffee beans", "Coffee grinder", "Green tea"], products.Select(product => product.Name));
        Assert.Equal(12.50m, products.Single(product => product.Sku == "COF-1").Price);
        Assert.Equal(5.25m, priceNow);
        Assert.Equal(4, afterwards.Count);
        Assert.Equal([31.00m, 39.00m], orders.Select(order => order.Total));
        Assert.All(orders, order => Assert.Equal("Ana Pérez", order.Customer!.Name));
        Assert.Equal(["Coffee beans", "Ceramic mug"], orders[0].Lines.Select(line => line.Product!.Name));
        Assert.Equal(25.00m, orders[0].Lines[0].Subtotal);
        Assert.Contains(shop.Log.Latest(), entry => entry.Way == wayName && entry.Sql.Contains("UPDATE Products") && !entry.Failed);
    }

    [Theory]
    [InlineData("memory")]
    [InlineData("disk")]
    public async Task The_queries_of_blazor_alone_give_what_they_say(string storage)
    {
        await using SampleShop shop = await SampleShop.StartAsync(storage);
        ShopQueries queries = shop.Queries;

        IReadOnlyList<Customer> customers = await queries.CustomersAsync();
        IReadOnlyList<Product> coffee = await queries.SearchAsync("coffee");
        PlacedOrder placed = await queries.PlaceOrderAsync(2, 3, 2);
        bool soldTooMany = await queries.SellAsync(2, 4, 100);
        long grinders = await queries.StockOfAsync(4);
        bool sold = await queries.SellAsync(2, 4, 1);

        Assert.Equal(["Ana Pérez", "Luis Gómez"], customers.Select(customer => customer.Name));
        Assert.Equal("Valencia", customers[0].Address!.City);
        Assert.Equal(["Ceramic mug", "Coffee beans", "Coffee grinder"], coffee.Select(product => product.Name).Order());
        Assert.Equal(12.00m, placed.Total);
        Assert.Single(placed.LineIds);
        Assert.False(soldTooMany);
        Assert.Equal(8, grinders);
        Assert.True(sold);
        Assert.Equal(7, await queries.StockOfAsync(4));
    }
}
