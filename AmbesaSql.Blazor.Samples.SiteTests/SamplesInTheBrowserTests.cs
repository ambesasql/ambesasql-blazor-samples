using AmbesaSql.Blazor.Samples.Examples.Database;
using AmbesaSql.Blazor.Samples.Localization;
using Microsoft.Playwright;

namespace AmbesaSql.Blazor.Samples.SiteTests;

/// <summary>
/// The site in the Microsoft Edge of the machine, without a window: the first page creates the database step by step in the private storage of the browser,
/// and every page of the menu then gives what it says, with nothing failing in the browser and every statement in the console.
/// </summary>
[Trait("Category", "Browser")]
public sealed class SamplesInTheBrowserTests(RunningBrowser browser) : IClassFixture<RunningBrowser>
{
    [Theory]
    [InlineData(SiteLanguage.English, 1280)]
    [InlineData(SiteLanguage.Spanish, 1280)]
    [InlineData(SiteLanguage.Spanish, 390)]
    public async Task The_database_is_created_by_the_first_page_and_every_sample_works(SiteLanguage language, int width)
    {
        SampleText text = language == SiteLanguage.Spanish ? SpanishText.Create() : EnglishText.Create();
        OpenedPage opened = await browser.OpenAsync(SampleSite.AddressOf(SamplePaths.HOME, language), width, 900);
        SampleVisitor visitor = new(opened, text);

        for (int step = 1; step <= ShopDatabase.Steps.Count; step++)
        {
            await visitor.PressAsync(string.Format(text.RunStep, step));
        }
        await visitor.SeeAsync(text.DatabaseReady);
        foreach (string way in SamplePaths.Ways)
        {
            await visitor.VisitAsync(way, "Coffee grinder");
        }
        await visitor.VisitAsync(SamplePaths.QUICK_GRID, "Ceramic mug");
        await visitor.SeeAsync(string.Format(text.ProductsAndPage, 4, 1, 2));
        string pagerLayout = await opened.Page.Locator(".paginator").EvaluateAsync<string>("pager => getComputedStyle(pager).display");
        await opened.Page.Locator(".paginator .go-next").ClickAsync();
        await visitor.SeeAsync(string.Format(text.ProductsAndPage, 4, 2, 2));
        await visitor.VisitAsync(SamplePaths.MASTER_DETAIL, "Luis Gómez");
        await opened.Page.GetByText("Ana Pérez").First.ClickAsync();
        await visitor.SeeAsync($"{text.Order} 1");
        await visitor.VisitAsync(SamplePaths.SEARCH, "CONTAINS");
        await visitor.PressAsync(text.Search);
        await opened.Page.Locator("article ol li").First.WaitForAsync();
        await visitor.VisitAsync(SamplePaths.RETURNING, text.OrderTwoMugs);
        await visitor.PressAsync(text.OrderTwoMugs);
        await visitor.SeeAsync($"{text.Total} 12.00");
        await visitor.VisitAsync(SamplePaths.TRANSACTION, text.GrindersInStock);
        await visitor.PressAsync(string.Format(text.Sell, 100));
        await visitor.SeeAsync(string.Format(text.NotSold, 100));
        foreach (string library in SamplePaths.Libraries)
        {
            await visitor.VisitAsync(library, "Coffee beans");
            await opened.Page.GetByText("Ana Pérez").First.ClickAsync();
            await visitor.SeeAsync("shipped");
        }
        await visitor.VisitAsync(SamplePaths.RADZEN, "Coffee beans");
        await opened.Page.Locator(".rz-grid-filter-icon").First.ClickAsync();
        await opened.Page.Locator(".rz-overlaypanel.rz-open .rz-apply-filter").WaitForAsync();
        string console = await opened.Page.Locator("section.console").InnerTextAsync();

        Assert.Equal("flex", pagerLayout);
        Assert.Empty(visitor.PagesThatOverflow);
        Assert.True(opened.Problems.Count == 0, string.Join(Environment.NewLine, opened.Problems));
        Assert.Contains("SELECT Id, Sku, Name, Description, Price, Stock FROM Products", console);
        Assert.Contains("ROLLBACK", console);
    }

    [Fact]
    public async Task A_sample_opened_by_its_address_finds_the_database_after_loading_the_page_again()
    {
        SampleText text = EnglishText.Create();
        OpenedPage opened = await browser.OpenAsync(SamplePaths.ENGINE, 1280, 900);
        SampleVisitor visitor = new(opened, text);

        await opened.Page.Locator("article").GetByRole(AriaRole.Link, new LocatorGetByRoleOptions { Name = text.CreateItFirst }).ClickAsync();
        for (int step = 1; step <= ShopDatabase.Steps.Count; step++)
        {
            await visitor.PressAsync(string.Format(text.RunStep, step));
        }
        await visitor.SeeAsync(text.DatabaseReady);
        await visitor.VisitAsync(SamplePaths.ENGINE, "Coffee grinder");
        await opened.Page.ReloadAsync();
        await visitor.SeeAsync("Coffee grinder");

        Assert.Empty(opened.Problems);
    }

    [Fact]
    public async Task The_language_selector_leads_to_the_same_page_and_the_page_says_its_addresses()
    {
        string spanishAddress = SampleSite.AddressOf(SamplePaths.DAPPER, SiteLanguage.Spanish);
        OpenedPage opened = await browser.OpenAsync(SamplePaths.HOME, 1280, 900);
        SampleVisitor visitor = new(opened, EnglishText.Create());

        await visitor.VisitAsync(SamplePaths.DAPPER, "QueryAsync");
        await opened.Page.Locator("#language-selector a[lang=es]").ClickAsync();
        await opened.Page.GetByText(SpanishText.Create().CreateItFirst).First.WaitForAsync();

        Assert.Equal(spanishAddress, new Uri(opened.Page.Url).AbsolutePath);
        Assert.Equal("es", await opened.Page.Locator("html").GetAttributeAsync("lang"));
        Assert.Equal(SampleSite.PUBLIC_ADDRESS + spanishAddress, await opened.Page.Locator("link[rel=canonical]").GetAttributeAsync("href"));
        Assert.Equal(SampleSite.PUBLIC_ADDRESS + SamplePaths.DAPPER, await opened.Page.Locator("link[hreflang=en]").GetAttributeAsync("href"));
        Assert.Empty(opened.Problems);
    }

    [Fact]
    public async Task The_links_of_the_footer_leave_the_application()
    {
        const string LINK = "/to/ambesasql/features";
        const string OTHER_SITE = "The other site";
        OpenedPage opened = await browser.OpenAsync(SamplePaths.HOME, 1280, 900);
        await opened.Page.Locator(".samples").WaitForAsync();
        await opened.Page.RouteAsync("**" + LINK, route => route.FulfillAsync(new RouteFulfillOptions { Body = OTHER_SITE }));

        await opened.Page.Locator($"footer a[href='{LINK}']").ClickAsync();
        await opened.Page.GetByText(OTHER_SITE).WaitForAsync();

        Assert.Equal(LINK, new Uri(opened.Page.Url).AbsolutePath);
    }
}
