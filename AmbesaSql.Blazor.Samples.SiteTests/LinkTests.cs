using System.Net;

namespace AmbesaSql.Blazor.Samples.SiteTests;

public sealed class LinkTests(RunningSite site) : IClassFixture<RunningSite>
{
    private const string PUBLIC_IMAGES = "https://demo.ambesasql.com/";

    public static TheoryData<string> Written() => new(SitePages.Written);

    [Theory]
    [MemberData(nameof(Written))]
    public async Task Every_link_of_the_header_and_the_footer_leads_somewhere(string page)
    {
        string html = await site.Client.GetStringAsync(page);
        List<string> broken = [];

        foreach (string link in SitePages.LinksOf(html).Distinct())
        {
            HttpResponseMessage response = await site.Client.GetAsync(link);
            if (!link.StartsWith('/') || response.StatusCode is not (HttpStatusCode.OK or HttpStatusCode.Found))
            {
                broken.Add(link);
            }
        }

        Assert.Empty(broken);
    }

    [Theory]
    [MemberData(nameof(Written))]
    public async Task The_addresses_of_the_other_sites_are_only_in_the_configuration_and_the_search_box(string page)
    {
        string html = await site.Client.GetStringAsync(page);

        Assert.DoesNotContain("https://", html.Replace(PUBLIC_IMAGES, string.Empty).Replace(SitePages.SearchBoxOf(page), string.Empty));
    }
}
