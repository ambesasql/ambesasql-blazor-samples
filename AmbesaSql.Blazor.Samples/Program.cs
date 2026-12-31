using AmbesaSql.Blazor.Samples;
using AmbesaSql.Blazor.Samples.Examples.Console;
using AmbesaSql.Blazor.Samples.Examples.Database;
using AmbesaSql.Blazor.Samples.Examples.Ways;
using AmbesaSql.Blazor.Samples.Layout;
using AmbesaSql.Blazor.Samples.Localization;
using AmbesaSql.Blazor.Samples.Shared;
using AmbesaSql.Data;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using Radzen;

WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<LanguageSelector>("#language-selector");
builder.RootComponents.Add<HeadOutlet>("head::after");

// The engine in the browser: its databases in the private storage of this site (OPFS), always Community without a license.
builder.Services.AddAmbesaSql(options => options.UseBrowser());
// ADO.NET on that same engine, for the pages of ADO.NET and Dapper.
builder.Services.AddAmbesaSqlDataSource("Database=" + ShopDatabase.NAME);

builder.Services.AddSingleton<StatementLog>();
builder.Services.AddScoped<ShopState>();
builder.Services.AddScoped<EngineWay>();
builder.Services.AddScoped<AdoNetWay>();
builder.Services.AddScoped<DapperWay>();
builder.Services.AddScoped<ShopQueries>();

// The texts of this site, in the language of its address.
builder.Services.AddScoped<SampleSite>();
builder.Services.AddScoped(services => services.GetRequiredService<SampleSite>().CreateText());

builder.Services.AddMudServices();
builder.Services.AddRadzenComponents();
builder.Services.AddAntDesign();

await builder.Build().RunAsync();
