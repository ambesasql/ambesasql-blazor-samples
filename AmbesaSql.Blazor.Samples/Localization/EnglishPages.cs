namespace AmbesaSql.Blazor.Samples.Localization;

public static class EnglishPages
{
    public static IReadOnlyDictionary<string, SamplePageText> All { get; } = new Dictionary<string, SamplePageText>
    {
        [SamplePaths.HOME] = new("1. Create the database", "Create the database",
            "AmbesaSQL® runs here, inside your browser: the database lives in the private storage of this site, and nothing leaves it. In the browser the engine is always "
            + "Community without a license: one database, 60 tables, no encryption. Run each step and look at the console below."),
        [SamplePaths.ENGINE] = new("The engine", "The engine directly",
            "<code>ISqlExecutor</code>, the API of the engine registered with <code>AddAmbesaSql</code>: a script with its parameters, and the rows as JSON with the relations nested."),
        [SamplePaths.ADO_NET] = new("ADO.NET", "ADO.NET",
            "<code>AmbesaSql.Data</code> with <code>AmbesaSql.Data.Embedded</code> on the same engine: <code>AddAmbesaSqlDataSource</code>, commands, parameters and a reader, "
            + "only with the methods <code>Async</code>, the only ones the browser can wait for."),
        [SamplePaths.DAPPER] = new("Dapper", "Dapper",
            "<code>AmbesaSql.Dapper</code> on the same connection: <code>QueryAsync</code>, <code>ExecuteAsync</code> and <code>QueryNestedAsync</code> for rows with their relations "
            + "nested. Only the methods <code>Async</code>."),
        [SamplePaths.QUICK_GRID] = new("QuickGrid", "QuickGrid",
            "The grid of Microsoft over the products the engine gives: sorting, a filter by name and pages, all in the browser."),
        [SamplePaths.MASTER_DETAIL] = new("Master and detail", "Master and detail",
            "The customers, each with its address nested, and the orders of the one you choose, each with its lines and their products: two <code>SELECT</code>, no <code>JOIN</code>."),
        [SamplePaths.SEARCH] = new("Full-text search", "Full-text search",
            "The full-text index on the name and the description of the products, searched with <code>CONTAINS</code> and sorted by <code>CONTAINS_RANK</code>. "
            + "Try <em>coffee</em>, <em>tea</em> or <em>ceramic -mug</em>."),
        [SamplePaths.RETURNING] = new("RETURNING", "RETURNING",
            "An order for Luis Gómez: the <code>INSERT</code> creates the order and its line, and <code>RETURNING</code> reads back what the engine generated, the key, the total and "
            + "the keys of the lines."),
        [SamplePaths.TRANSACTION] = new("Transactions", "Transactions",
            "A sale is two writes, the stock and the order, between <code>BEGIN</code> and <code>COMMIT</code>. When there is not enough stock, its <code>CHECK</code> fails and "
            + "<code>ROLLBACK</code> leaves everything as it was."),
        [SamplePaths.MUD_BLAZOR] = new("MudBlazor", "MudBlazor",
            "<code>MudDataGrid</code> over the products of the engine, with sorting, filters, pages and the price edited in its cell; and the customers with their orders, each order "
            + "with its lines."),
        [SamplePaths.RADZEN] = new("Radzen", "Radzen",
            "<code>RadzenDataGrid</code> over the products of the engine, with sorting, filters, pages and the price edited in its row; and the customers with their orders, each order "
            + "with its lines."),
        [SamplePaths.ANT_DESIGN] = new("Ant Design", "Ant Design",
            "The <code>Table</code> of Ant Design over the products of the engine, with sorting, a filter, pages and the price edited in its row; and the customers with their orders, "
            + "each order with its lines.")
    };
}
