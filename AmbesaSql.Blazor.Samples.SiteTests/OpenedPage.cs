using Microsoft.Playwright;

namespace AmbesaSql.Blazor.Samples.SiteTests;

/// <summary>A page with what went wrong in it since it was opened.</summary>
public sealed class OpenedPage
{
    private const string OVERFLOWS = "document.documentElement.scrollWidth > document.documentElement.clientWidth";

    // A Debug build asks for the settings of hot reload, which only Visual Studio and dotnet watch serve.
    private const string DEVELOPMENT_TOOLS_PATH = "/_framework/dotnet-browser-tools/";

    public OpenedPage(IPage page)
    {
        Page = page;
        page.Console += (_, message) =>
        {
            if (message.Type == "error" && !message.Location.Contains(DEVELOPMENT_TOOLS_PATH, StringComparison.Ordinal))
            {
                Problems.Add(message.Text);
            }
        };
        page.PageError += (_, error) => Problems.Add(error);
    }

    public IPage Page { get; }

    public List<string> Problems { get; } = [];

    public Task<bool> OverflowsAsync() => Page.EvaluateAsync<bool>(OVERFLOWS);
}
