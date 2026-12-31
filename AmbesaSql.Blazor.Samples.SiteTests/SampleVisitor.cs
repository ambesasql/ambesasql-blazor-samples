using AmbesaSql.Blazor.Samples.Localization;
using Microsoft.Playwright;

namespace AmbesaSql.Blazor.Samples.SiteTests;

/// <summary>Goes around the samples as a visitor does, by the links of the menu that the width of the window shows.</summary>
internal sealed class SampleVisitor(OpenedPage opened, SampleText text)
{
    private const int LONGEST_REPORT = 1500;

    public List<string> PagesThatOverflow { get; } = [];

    public async Task VisitAsync(string path, string expected)
    {
        ILocator collapsedMenu = opened.Page.Locator(".samples-navigation-collapsible summary");
        bool isNarrow = await collapsedMenu.IsVisibleAsync();
        if (isNarrow)
        {
            await collapsedMenu.ClickAsync();
        }
        string menu = isNarrow ? ".samples-navigation-collapsible" : ".samples-navigation";
        await opened.Page.Locator(menu).GetByRole(AriaRole.Link, new LocatorGetByRoleOptions { Name = text.Pages[path].MenuName, Exact = true }).ClickAsync();
        await opened.Page.Locator("article h1").GetByText(text.Pages[path].Title).WaitForAsync();
        await SeeAsync(expected);
        if (await opened.OverflowsAsync())
        {
            PagesThatOverflow.Add(path);
        }
    }

    public Task PressAsync(string button) =>
        opened.Page.Locator("article").GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = button, Exact = true }).ClickAsync();

    public async Task SeeAsync(string expected)
    {
        try
        {
            await opened.Page.Locator("article").GetByText(expected).First.WaitForAsync();
        }
        catch (TimeoutException)
        {
            string content = await opened.Page.Locator(".samples-content").InnerTextAsync();
            throw new TimeoutException($"'{expected}' never appeared in {opened.Page.Url}.{Environment.NewLine}{string.Join(Environment.NewLine, opened.Problems)}"
                + $"{Environment.NewLine}{content[..Math.Min(content.Length, LONGEST_REPORT)]}");
        }
    }
}
