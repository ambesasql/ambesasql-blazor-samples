using AmbesaSql.Blazor.Samples.Examples.Console;
using AmbesaSql.Blazor.Samples.Examples.Database;
using AmbesaSql.Blazor.Samples.Examples.Ways;
using AmbesaSql.Data;
using AmbesaSql.Entities.Interfaces.SQL;
using AmbesaSql.Entities.Sql;
using Microsoft.Extensions.DependencyInjection;

namespace AmbesaSql.Blazor.Samples.Tests;

/// <summary>
/// The application of the samples as its Program registers it, with the storage of the test in place of the one of the browser: the engine, the connection
/// of ADO.NET on it, the console and the ways; with the database Shop made by its steps, and dropped when it is disposed.
/// </summary>
internal sealed class SampleShop : IAsyncDisposable
{
    private readonly ServiceProvider Services;
    private readonly AsyncServiceScope Scope;

    private SampleShop(ServiceProvider services)
    {
        Services = services;
        Scope = services.CreateAsyncScope();
    }

    public StatementLog Log => Scope.ServiceProvider.GetRequiredService<StatementLog>();

    public ShopQueries Queries => Scope.ServiceProvider.GetRequiredService<ShopQueries>();

    public IShopWay Way(string name) => Scope.ServiceProvider.GetServices<IShopWay>().Single(way => way.Name == name);

    public static async Task<SampleShop> StartAsync(string storage)
    {
        ServiceCollection services = new ServiceCollection();
        services.AddAmbesaSql(options =>
        {
            if(storage == "disk")
                options.UseDiskStorage();
            else
                options.UseMemoryStorage();
            options.UseDotNetCryptography().UseDotNetRandomGenerator();
        });
        services.AddAmbesaSqlDataSource("Database=" + ShopDatabase.NAME);
        services.AddSingleton<StatementLog>();
        services.AddScoped<IShopWay, EngineWay>();
        services.AddScoped<IShopWay, AdoNetWay>();
        services.AddScoped<IShopWay, DapperWay>();
        services.AddScoped<ShopQueries>();
        SampleShop shop = new SampleShop(services.BuildServiceProvider());
        await shop.ExecuteAsync(ShopDatabase.DROP);
        foreach(SetupStep step in ShopDatabase.Steps)
        {
            IReadOnlyList<SqlStatementResult> results = await shop.ExecuteAsync(step.Sql);
            Assert.All(results, result => Assert.True(result.Succeeded, $"{step.Title}: {result.Statement}: {result.Message}"));
        }
        return shop;
    }

    public async Task<IReadOnlyList<SqlStatementResult>> ExecuteAsync(string sql) => await Scope.ServiceProvider.GetRequiredService<ISqlExecutor>().ExecuteAsync(sql);

    public async ValueTask DisposeAsync()
    {
        await Scope.DisposeAsync();
        await using(AsyncServiceScope dropping = Services.CreateAsyncScope())
            await dropping.ServiceProvider.GetRequiredService<ISqlExecutor>().ExecuteAsync(ShopDatabase.DROP);
        await Services.DisposeAsync();
    }
}
