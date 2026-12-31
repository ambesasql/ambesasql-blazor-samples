using System.Text.RegularExpressions;
using AmbesaSql.Blazor.Samples.Localization;

namespace AmbesaSql.Blazor.Samples.LocalSite;

/// <summary>The HTML file of each sample: the home page of its language with the title and the introduction of the sample, so that they are read without the application.</summary>
public sealed partial class SamplePageFiles(string siteFolder)
{
    public static IEnumerable<string> Paths => SamplePaths.All.Where(path => path != SamplePaths.HOME);

    public string FileOf(string path, SiteLanguage language)
    {
        string name = path == SamplePaths.HOME ? "/index" : path;
        return Path.Combine(siteFolder, SampleSite.AddressOf(name, language).TrimStart('/') + ".html");
    }

    public string Compose(string path, SiteLanguage language)
    {
        SampleText text = language == SiteLanguage.Spanish ? SpanishText.Create() : EnglishText.Create();
        SamplePageText page = text.Pages[path];
        string title = $"{page.Title} | AmbesaSQL® {text.Samples}";
        string description = Tag().Replace(page.Introduction, string.Empty);
        string html = Read(FileOf(SamplePaths.HOME, language));

        html = Fill(html, "<title>", "</title>", title);
        html = Fill(html, "<meta name=\"description\" content=\"", "\">", description);
        html = Fill(html, "<meta property=\"og:title\" content=\"", "\">", title);
        html = Fill(html, "<meta property=\"og:description\" content=\"", "\">", description);
        html = Fill(html, "<meta property=\"og:url\" content=\"", "\">", SampleSite.PUBLIC_ADDRESS + SampleSite.AddressOf(path, language));
        html = Fill(html, "<h1 class=\"headline-large\">", "</h1>", page.Title);
        html = Fill(html, "</h1>\n<p>", "</p>", page.Introduction);
        return html
            .Replace("data-spanish=\"/es/\"", $"data-spanish=\"{SampleSite.AddressOf(path, SiteLanguage.Spanish)}\"")
            .Replace("href=\"/\" hreflang=\"en\"", $"href=\"{SampleSite.AddressOf(path, SiteLanguage.English)}\" hreflang=\"en\"")
            .Replace("href=\"/es/\" hreflang=\"es\"", $"href=\"{SampleSite.AddressOf(path, SiteLanguage.Spanish)}\" hreflang=\"es\"");
    }

    public void WriteAll()
    {
        foreach (SiteLanguage language in Enum.GetValues<SiteLanguage>())
        {
            foreach (string path in Paths)
            {
                string file = FileOf(path, language);
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                File.WriteAllText(file, Compose(path, language));
            }
        }
    }

    public static string Read(string file) => File.ReadAllText(file).ReplaceLineEndings("\n");

    /// <summary>The folder of the site in the repository, from a program built inside it.</summary>
    public static string FindSiteFolder(string startFolder)
    {
        string relativeFolder = Path.Combine("AmbesaSql.Blazor.Samples", "wwwroot");
        DirectoryInfo? folder = new(startFolder);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, relativeFolder, "index.html")))
        {
            folder = folder.Parent;
        }

        return Path.Combine(folder?.FullName ?? throw new DirectoryNotFoundException($"{relativeFolder} is not above {startFolder}."), relativeFolder);
    }

    private static string Fill(string html, string start, string end, string text)
    {
        int startPosition = html.IndexOf(start, StringComparison.Ordinal);
        if (startPosition < 0)
        {
            throw new InvalidDataException($"The home page has no {start}");
        }

        int textPosition = startPosition + start.Length;
        return html[..textPosition] + text + html[html.IndexOf(end, textPosition, StringComparison.Ordinal)..];
    }

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex Tag();
}
