using System.Net;
using AmbesaSql.Blazor.Samples.Localization;

namespace AmbesaSql.Blazor.Samples.SiteTests;

public sealed class ConfigurationTests(RunningSite site) : IClassFixture<RunningSite>
{
    private const string CONFIGURATION_FILE = "staticwebapp.config.json";
    private const int MAXIMUM_CONFIGURATION_BYTES = 20 * 1024;

    public static TheoryData<string> Pages() => new(SitePages.All);

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task Each_sample_opens_by_its_address_in_its_language(string page)
    {
        string language = page.StartsWith("/es/", StringComparison.Ordinal) ? "es" : "en";
        HttpResponseMessage response = await site.Client.GetAsync(page);
        string html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains($"<html lang=\"{language}\"", html);
        Assert.Contains("id=\"app\"", html);
    }

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task Only_an_English_page_can_go_to_its_Spanish_one(string page)
    {
        const string LANGUAGE_SCRIPT = "<script src=\"/js/language.js\"";
        string html = await site.Client.GetStringAsync(page);

        if (page.StartsWith("/es/", StringComparison.Ordinal))
        {
            Assert.DoesNotContain(LANGUAGE_SCRIPT, html);
        }
        else
        {
            Assert.Contains($"{LANGUAGE_SCRIPT} data-spanish=\"/es{page}\"></script>", html);
        }
    }

    [Theory]
    [InlineData("/missing")]
    [InlineData("/es/missing")]
    [InlineData("/ways/missing")]
    [InlineData("/staticwebapp.config.json")]
    public async Task What_does_not_exist_answers_404_with_its_page(string path)
    {
        HttpResponseMessage response = await site.Client.GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("Page not found", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task The_sitemap_lists_every_page()
    {
        string sitemap = await site.Client.GetStringAsync("/sitemap.xml");

        Assert.All(SitePages.All, path => Assert.Contains($"<loc>{SampleSite.PUBLIC_ADDRESS}{path}</loc>", sitemap));
        Assert.All(LocalSite.MarkdownPages.MarkdownFile.Paths, path => Assert.Contains($"<loc>{SampleSite.PUBLIC_ADDRESS}{path}</loc>", sitemap));
        Assert.Equal(SitePages.All.Count() + LocalSite.MarkdownPages.MarkdownFile.Paths.Count, sitemap.Split("<loc>").Length - 1);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/es/")]
    public async Task Search_engines_can_index_every_page(string path)
    {
        HttpResponseMessage page = await site.Client.GetAsync(path);
        string html = await page.Content.ReadAsStringAsync();
        string robots = await site.Client.GetStringAsync("/robots.txt");

        Assert.False(page.Headers.Contains("X-Robots-Tag"));
        Assert.DoesNotContain("noindex", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Disallow", robots);
    }

    [Fact]
    public async Task The_start_of_the_application_is_always_asked_for_again()
    {
        HttpResponseMessage response = await site.Client.GetAsync("/_framework/blazor.webassembly.js");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("no-cache", response.Headers.CacheControl?.ToString());
    }

    [Fact]
    public void The_configuration_is_within_the_limit_of_Azure()
    {
        Assert.InRange(site.Files.GetFileInfo(CONFIGURATION_FILE).Length, 1, MAXIMUM_CONFIGURATION_BYTES);
    }
}
