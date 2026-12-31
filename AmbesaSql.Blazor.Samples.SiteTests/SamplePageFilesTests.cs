using AmbesaSql.Blazor.Samples.LocalSite;
using AmbesaSql.Blazor.Samples.Localization;

namespace AmbesaSql.Blazor.Samples.SiteTests;

public sealed class SamplePageFilesTests(RunningSite site) : IClassFixture<RunningSite>
{
    public static TheoryData<string, SiteLanguage> Samples()
    {
        TheoryData<string, SiteLanguage> samples = [];
        foreach (string path in SamplePageFiles.Paths)
        {
            samples.Add(path, SiteLanguage.English);
            samples.Add(path, SiteLanguage.Spanish);
        }

        return samples;
    }

    [Theory]
    [MemberData(nameof(Samples))]
    public async Task Each_sample_says_its_title_and_its_introduction_without_the_application(string path, SiteLanguage language)
    {
        SamplePageText text = (language == SiteLanguage.Spanish ? SpanishPages.All : EnglishPages.All)[path];
        string html = await site.Client.GetStringAsync(SampleSite.AddressOf(path, language));

        Assert.Contains($"<h1 class=\"headline-large\">{text.Title}</h1>", html);
        Assert.Contains($"<p>{text.Introduction}</p>", html);
        Assert.Contains($"<title>{text.Title} | AmbesaSQL®", html);
    }

    [Theory]
    [MemberData(nameof(Samples))]
    public void The_file_of_each_sample_is_the_home_page_with_its_texts(string path, SiteLanguage language)
    {
        SamplePageFiles files = new(SamplePageFiles.FindSiteFolder(AppContext.BaseDirectory));
        string file = files.FileOf(path, language);

        Assert.True(files.Compose(path, language) == SamplePageFiles.Read(file),
            $"{file} is different: run the project AmbesaSql.Blazor.Samples.LocalSite with the argument pages.");
    }
}
