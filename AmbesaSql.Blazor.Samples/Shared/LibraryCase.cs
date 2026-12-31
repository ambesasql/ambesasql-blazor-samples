using AmbesaSql.Blazor.Samples.Examples.Model;
using AmbesaSql.Blazor.Samples.Examples.Ways;
using AmbesaSql.Blazor.Samples.Localization;
using Microsoft.AspNetCore.Components;

namespace AmbesaSql.Blazor.Samples.Shared;

/// <summary>
/// The case every page of a component library does, so only the markup of its library changes: the products for the grid, a price saved after editing it,
/// the customers and the orders of the one chosen. It goes through the engine directly; the message is what the engine refused, if anything.
/// </summary>
public abstract class LibraryCase : ComponentBase
{
    [Inject] protected EngineWay Engine { get; set; } = default!;

    [Inject] protected ShopQueries Queries { get; set; } = default!;

    [Inject] protected SampleText Text { get; set; } = default!;

    protected List<Product> Products { get; private set; } = [];

    protected List<Customer> Customers { get; private set; } = [];

    protected List<Order> Orders { get; private set; } = [];

    protected Customer? Chosen { get; private set; }

    protected string Message { get; private set; } = string.Empty;

    protected async Task LoadAsync()
    {
        Products = (await Engine.ProductsAsync()).ToList();
        Customers = (await Queries.CustomersAsync()).ToList();
    }

    protected async Task SavePriceAsync(Product product)
    {
        try
        {
            await Engine.UpdatePriceAsync(product.Id, product.Price);
            Message = string.Format(Text.Saved, product.Name, product.Price);
        }
        catch(InvalidOperationException refused)
        {
            Message = refused.Message;
            Products = (await Engine.ProductsAsync()).ToList();
        }
    }

    protected async Task ChooseAsync(Customer customer)
    {
        Chosen = customer;
        Orders = (await Engine.OrdersOfAsync(customer.Id)).ToList();
    }
}
