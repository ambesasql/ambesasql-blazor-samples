using System.Net;
using System.Text.RegularExpressions;
using AmbesaSql.Blazor.Samples.Localization;

namespace AmbesaSql.Blazor.Samples.SiteTests;

internal static partial class SitePages
{
    public const string ENGLISH_HOME = "/";
    public const string SPANISH_HOME = "/es/";
    public const string NOT_FOUND = "/404.html";

    public static IEnumerable<string> Written => [ENGLISH_HOME, SPANISH_HOME, NOT_FOUND];

    public static IEnumerable<string> All => Enum.GetValues<SiteLanguage>()
        .SelectMany(language => SamplePaths.All.Select(path => SampleSite.AddressOf(path, language)));

    public static string SearchBoxOf(string page) => page.StartsWith("/es/", StringComparison.Ordinal)
        ? "<form class=\"site-search\" action=\"https://ambesasql.com/es/docs/buscar\" method=\"get\" role=\"search\">"
        : "<form class=\"site-search\" action=\"https://ambesasql.com/docs/search\" method=\"get\" role=\"search\">";

    public static IEnumerable<string> LinksOf(string html) =>
        LinkPattern().Matches(html).Select(match => WebUtility.HtmlDecode(match.Groups[1].Value));

    [GeneratedRegex("(?:href|src)=\"([^\"]*)\"")]
    private static partial Regex LinkPattern();
}
