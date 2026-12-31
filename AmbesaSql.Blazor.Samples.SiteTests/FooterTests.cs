using System.Net;
using System.Text.RegularExpressions;
using AmbesaSql.Blazor.Samples.Localization;

namespace AmbesaSql.Blazor.Samples.SiteTests;

public sealed partial class FooterTests(RunningSite site) : IClassFixture<RunningSite>
{
    private const string START = "<footer";
    private const string END = "</footer>";

    [Fact]
    public async Task The_page_that_is_not_found_has_the_same_footer()
    {
        Assert.Equal(await FooterOfAsync(SitePages.ENGLISH_HOME), await FooterOfAsync(SitePages.NOT_FOUND));
    }

    [Fact]
    public async Task Both_languages_link_to_the_same_places_in_the_same_order()
    {
        string english = await FooterOfAsync(SitePages.ENGLISH_HOME);
        string spanish = await FooterOfAsync(SitePages.SPANISH_HOME);

        Assert.Equal(SitePages.LinksOf(english), SitePages.LinksOf(spanish).Select(EnglishOf));
    }

    [Theory]
    [InlineData(SitePages.ENGLISH_HOME, "footer-en.txt")]
    [InlineData(SitePages.SPANISH_HOME, "footer-es.txt")]
    public async Task The_footer_has_every_group_and_every_link(string home, string expectedFile)
    {
        List<string> found = [];
        foreach (Match match in TitleOrLink().Matches(await FooterOfAsync(home)))
        {
            string text = WebUtility.HtmlDecode(match.Groups["text"].Value);
            string address = match.Groups["address"].Value;
            found.Add(address.Length == 0 ? text : $"{text} > {await DestinationOfAsync(address)}");
        }

        Assert.Equal(await File.ReadAllLinesAsync(Path.Combine(AppContext.BaseDirectory, expectedFile)), found);
    }

    [Fact]
    public async Task Every_page_has_the_footer_of_the_home_page_of_its_language()
    {
        foreach (string page in SitePages.All)
        {
            string home = page.StartsWith(SitePages.SPANISH_HOME, StringComparison.Ordinal) ? SitePages.SPANISH_HOME : SitePages.ENGLISH_HOME;
            Assert.Equal(await FooterOfAsync(home), await FooterOfAsync(page));
        }
    }

    [Fact]
    public async Task Every_page_has_the_search_box_of_its_language()
    {
        foreach (string page in SitePages.All.Append(SitePages.NOT_FOUND))
        {
            Assert.Contains(SitePages.SearchBoxOf(page), await FooterOfAsync(page));
        }
    }

    [Fact]
    public async Task The_search_box_can_be_sent()
    {
        HttpResponseMessage response = await site.Client.GetAsync(SitePages.ENGLISH_HOME);

        Assert.Contains("form-action https://ambesasql.com;", response.Headers.GetValues("Content-Security-Policy").Single());
    }

    private static string EnglishOf(string link) => link.StartsWith("/es/", StringComparison.Ordinal) ? link[3..] : link;

    [GeneratedRegex("<(?:h2 class=\"site-footer-title\"|a href=\"(?<address>[^\"]*)\")>(?<text>[^<]*)</")]
    private static partial Regex TitleOrLink();

    private async Task<string> DestinationOfAsync(string address)
    {
        HttpResponseMessage response = await site.Client.GetAsync(address);
        return response.Headers.Location?.OriginalString ?? SampleSite.PUBLIC_ADDRESS + address;
    }

    private async Task<string> FooterOfAsync(string path)
    {
        string html = await site.Client.GetStringAsync(path);
        return html[html.IndexOf(START, StringComparison.Ordinal)..html.IndexOf(END, StringComparison.Ordinal)];
    }
}
