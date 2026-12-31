using Microsoft.Playwright;

namespace AmbesaSql.Blazor.Samples.SiteTests;

/// <summary>The site with Microsoft Edge open on it. Each page it opens has its own storage, so its own database.</summary>
public sealed class RunningBrowser : IAsyncLifetime
{
    private const int TIMEOUT_MILLISECONDS = 30000;

    private IPlaywright? Playwright;
    private IBrowser? Edge;

    public RunningSite Site { get; } = new();

    public async Task InitializeAsync()
    {
        await Site.InitializeAsync();
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        Edge = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Channel = "msedge", Headless = true });
    }

    public async Task<OpenedPage> OpenAsync(string path, int width, int height)
    {
        IBrowserContext context = await Edge!.NewContextAsync(new BrowserNewContextOptions
        {
            Locale = "en-US",
            ViewportSize = new ViewportSize { Width = width, Height = height }
        });
        IPage page = await context.NewPageAsync();
        page.SetDefaultTimeout(TIMEOUT_MILLISECONDS);
        OpenedPage opened = new(page);
        await page.GotoAsync(Site.Address + path);
        return opened;
    }

    public async Task DisposeAsync()
    {
        await Edge!.DisposeAsync();
        Playwright!.Dispose();
        await Site.DisposeAsync();
    }
}
