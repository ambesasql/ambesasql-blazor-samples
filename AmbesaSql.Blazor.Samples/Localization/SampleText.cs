namespace AmbesaSql.Blazor.Samples.Localization;

/// <summary>The texts of the site in one language. The code, the SQL and the data of the samples are always in English.</summary>
public sealed class SampleText
{
    public required IReadOnlyDictionary<string, SamplePageText> Pages { get; init; }

    public required IReadOnlyList<SetupStepText> Steps { get; init; }

    public required string Samples { get; init; }

    public required string Ways { get; init; }

    public required string BlazorAlone { get; init; }

    public required string Libraries { get; init; }

    public required string Language { get; init; }

    public required string NothingHere { get; init; }

    public required string RunStep { get; init; }

    public required string DatabaseReady { get; init; }

    public required string EverySampleWorks { get; init; }

    public required string DeleteDatabase { get; init; }

    public required string DatabaseDeleted { get; init; }

    public required string LookingForDatabase { get; init; }

    public required string DatabaseMissing { get; init; }

    public required string CreateItFirst { get; init; }

    public required string TheCode { get; init; }

    public required string Console { get; init; }

    public required string Clear { get; init; }

    public required string Parameters { get; init; }

    public required string Products { get; init; }

    public required string Name { get; init; }

    public required string Price { get; init; }

    public required string Add { get; init; }

    public required string Added { get; init; }

    public required string Edit { get; init; }

    public required string Save { get; init; }

    public required string Saved { get; init; }

    public required string Delete { get; init; }

    public required string Order { get; init; }

    public required string Total { get; init; }

    public required string Lines { get; init; }

    public required string At { get; init; }

    public required string OrdersOf { get; init; }

    public required string CustomersAndOrders { get; init; }

    public required string FilterByName { get; init; }

    public required string ProductsAndPage { get; init; }

    public required string Words { get; init; }

    public required string Search { get; init; }

    public required string OrderTwoMugs { get; init; }

    public required string GrindersInStock { get; init; }

    public required string Sell { get; init; }

    public required string Sold { get; init; }

    public required string NotSold { get; init; }
}
