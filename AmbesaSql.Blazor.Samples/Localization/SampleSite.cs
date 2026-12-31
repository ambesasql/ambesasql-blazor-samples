using Microsoft.AspNetCore.Components;

namespace AmbesaSql.Blazor.Samples.Localization;

/// <summary>The language of the visitor, which is that of the address, and the addresses of the pages in it.</summary>
public sealed class SampleSite(NavigationManager navigation)
{
    public const string PUBLIC_ADDRESS = "https://demo.ambesasql.com";

    private const string SPANISH_START = "/es";

    public SiteLanguage Language { get; } = LanguageOf(new Uri(navigation.Uri).AbsolutePath);

    /// <summary>The page the visitor is on, as SamplePaths names it.</summary>
    public string CurrentPath
    {
        get
        {
            string address = new Uri(navigation.Uri).AbsolutePath;
            string path = LanguageOf(address) == SiteLanguage.Spanish ? address[SPANISH_START.Length..] : address;
            return path.Length == 0 ? SamplePaths.HOME : path;
        }
    }

    public SampleText CreateText() => Language == SiteLanguage.Spanish ? SpanishText.Create() : EnglishText.Create();

    public string AddressOf(string path) => AddressOf(path, Language);

    public static string AddressOf(string path, SiteLanguage language) => language == SiteLanguage.Spanish ? SPANISH_START + path : path;

    private static SiteLanguage LanguageOf(string address) =>
        address == SPANISH_START || address.StartsWith(SPANISH_START + "/", StringComparison.Ordinal) ? SiteLanguage.Spanish : SiteLanguage.English;
}
