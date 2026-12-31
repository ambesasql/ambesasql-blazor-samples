# AmbesaSQL® in Blazor WebAssembly

The site <https://demo.ambesasql.com>: samples that run AmbesaSQL® inside the browser. There is no server: each visitor has their own database in the
private storage of the site (OPFS). Clone it, run it and copy what you need: [the license](LICENSE.md) lets you use the code in your own applications.

This repository needs nothing from any other. The engine comes in NuGet packages.

| What | Where |
|---|---|
| The Blazor WebAssembly application: the pages, the console and the code of each sample on its page | `AmbesaSql.Blazor.Samples` |
| The samples themselves, without Blazor: the database, the model and each way of talking to the engine | `AmbesaSql.Blazor.Samples.Examples` |
| The page that loads the application in each language, with the header, the help block and the footer | `AmbesaSql.Blazor.Samples/wwwroot/index.html` and `wwwroot/es/index.html`; `404.html` is changed by hand |
| The only script of our own: an English page opens in Spanish when the browser is in Spanish, unless the visitor comes from one of our sites, where the language is already chosen. It stores nothing | `wwwroot/js/language.js`; each English page says its Spanish one in `data-spanish` |
| The texts, in English and Spanish. The code, the SQL and the data are in English in both | `AmbesaSql.Blazor.Samples/Localization` |
| The addresses of the other sites, the headers and the 404 page | `wwwroot/staticwebapp.config.json`; the pages link to `/to/...`. Azure limits this file to 20 KB |
| Every page in Markdown, one file per language, at `/ai/pages-en.md` and `/ai/pages-es.md`. The search of ambesasql.com and the MCP server read them | Not in the repository: the publication writes them from the pages of `sitemap.xml`, with the argument `markdown <folder of the site>` of the program below |
| The program that shows the site on your machine | `AmbesaSql.Blazor.Samples.LocalSite` |
| The tests of the samples, without a browser | `AmbesaSql.Blazor.Samples.Tests` |
| The tests of the site: its addresses, texts, links and footer, and every sample in a browser | `AmbesaSql.Blazor.Samples.SiteTests` |

A new sample page needs its two routes in the page, its route in `SamplePaths.cs`, its texts in both languages and its addresses in `sitemap.xml`.
Each sample has its own HTML file in each language, so that its title and its introduction are read without the application. After changing those
texts or one of the two home pages, write the files again:

```
dotnet run --project AmbesaSql.Blazor.Samples.LocalSite -- pages
```

## On your machine

It needs the .NET 11 SDK. To see the site at `https://localhost:7175`, with the same addresses, redirects and headers as when it is published:

```
dotnet run --project AmbesaSql.Blazor.Samples.LocalSite
```

Follow the first page, which creates the database step by step.

The tests. Those of the category `Browser` need Microsoft Edge:

```
dotnet test
```

To check what will be published, which is trimmed and is not the same as what is built, publish it and give its folder to the site or to the tests:

```
dotnet publish AmbesaSql.Blazor.Samples -c Release -o published
dotnet run --project AmbesaSql.Blazor.Samples.LocalSite -- published/wwwroot
SAMPLES_PUBLISHED_FOLDER=<full path of published/wwwroot> dotnet test
```

## The packages

`AmbesaSql.Browser`, the engine for the browser in one package (`AddAmbesaSql(options => options.UseBrowser())`), `AmbesaSql.Data`,
`AmbesaSql.Data.Embedded` and `AmbesaSql.Dapper`. They come from nuget.org since the launch; before it, a folder with them has to be added as a
source in a `nuget.config` above this one.

## What the browser allows

In the browser AmbesaSQL® is always Community without a license: **one database and 60 tables, without encryption**. Every sample fits in it.

The browser cannot wait, so **only the methods `Async`** work. A synchronous method that would have to wait throws `SynchronousCallException`; one whose
work already ended, as the `Dispose` of a reader read to its end, returns. With Dapper, **open the connection first with `OpenAsync`**: on a closed
connection Dapper opens it and closes it with `Close`, which would have to wait.

**Load data only when the database exists.** Anyone can open a page by its address before creating it: `NeedsShop` checks it and calls `OnReady`.

## The samples

- **Create the database**: each statement shown before it runs, the relations `ITEM` and `ARRAY`, the indexes and one `INSERT` per document.
- **Three ways to talk to the engine, with the same case**: the engine directly (`ISqlExecutor`), ADO.NET (`AmbesaSql.Data` with
  `AmbesaSql.Data.Embedded`) and Dapper (`AmbesaSql.Dapper`).
- **Blazor alone**: `QuickGrid`, master and detail through a relation, full-text search, `RETURNING` and a transaction.
- **Component libraries**, the same grid and master and detail: MudBlazor, Radzen and Ant Design. Fluent UI Blazor 4 is not here yet: its script
  registers an event that .NET 11 refuses, and the whole application fails when it loads. DevExpress, Telerik and Syncfusion are not here: they need a
  license or a key.
- **The console**, at the bottom of every page: each statement sent to the engine, with its parameters, the time it took and its rows.

**Not here**: Entity Framework Core, which is not supported in the browser, and the client `AmbesaSql.Client`, which talks to AmbesaSQL® Server by TCP
and WebAssembly cannot open TCP connections; both are for .NET applications outside the browser.

## Publishing

Each push to the main branch publishes the application, runs over the result the tests that need no browser and uploads it to Azure Static Web Apps
(`.github/workflows/publish.yml`). The repository needs the secret `AZURE_STATIC_WEB_APPS_API_TOKEN_ICY_MUD_06EC75E10`, the deployment token of the Static Web App, which Azure created.

## License

You may copy, change and use the code of the samples in your own applications, commercial ones too, but not publish the whole site as your own nor use
the trademark. See [LICENSE.md](LICENSE.md). The AmbesaSQL® packages are used under the EULA ([EULA.txt](EULA.txt)).

© 2026 Sergi Ortiz Gómez. AmbesaSQL® is a registered trademark.
