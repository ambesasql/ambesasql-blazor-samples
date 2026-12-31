using AmbesaSql.Blazor.Samples.Examples.Database;

namespace AmbesaSql.Blazor.Samples.Localization;

public static class EnglishText
{
    public static SampleText Create() => new()
    {
        Pages = EnglishPages.All,
        Steps = ShopDatabase.Steps.Select(step => new SetupStepText(step.Title, step.Explanation)).ToList(),
        Samples = "Samples",
        Ways = "Ways to talk to the engine",
        BlazorAlone = "Blazor alone",
        Libraries = "Component libraries",
        Language = "Language",
        NothingHere = "There is nothing here.",
        RunStep = "Run step {0}",
        DatabaseReady = "The database is ready.",
        EverySampleWorks = "Every sample of the menu works on it now.",
        DeleteDatabase = "Delete the database and start again",
        DatabaseDeleted = "Deleted.",
        LookingForDatabase = "Looking for the database...",
        DatabaseMissing = "The database Shop does not exist yet in this browser:",
        CreateItFirst = "create it first",
        TheCode = "The code",
        Console = "Statements sent to the engine",
        Clear = "Clear",
        Parameters = "parameters",
        Products = "Products",
        Name = "Name",
        Price = "Price",
        Add = "Add a product",
        Added = "Product {0} added.",
        Edit = "Edit",
        Save = "Save",
        Saved = "{0}: {1:0.00} saved.",
        Delete = "Delete",
        Order = "Order",
        Total = "total",
        Lines = "lines",
        At = "at",
        OrdersOf = "The orders of {0}, with their lines",
        CustomersAndOrders = "Customers and their orders",
        FilterByName = "Filter by name",
        ProductsAndPage = "Products: {0} · Page {1} of {2}",
        Words = "Words",
        Search = "Search",
        OrderTwoMugs = "Order 2 ceramic mugs",
        GrindersInStock = "Coffee grinders in stock:",
        Sell = "Sell {0}",
        Sold = "Sold {0}: COMMIT.",
        NotSold = "Not enough stock for {0}: ROLLBACK, nothing changed."
    };
}
