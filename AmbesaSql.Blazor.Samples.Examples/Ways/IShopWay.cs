using AmbesaSql.Blazor.Samples.Examples.Model;

namespace AmbesaSql.Blazor.Samples.Examples.Ways;

/// <summary>The same case done by each way of talking to the engine, so their code can be compared: the products, add, change and delete one, and the orders of a customer.</summary>
public interface IShopWay
{
    string Name { get; }

    Task<IReadOnlyList<Product>> ProductsAsync();

    Task<long> AddProductAsync(Product product);

    Task UpdatePriceAsync(long productId, decimal price);

    Task DeleteProductAsync(long productId);

    Task<IReadOnlyList<Order>> OrdersOfAsync(long customerId);
}
