using System.Reflection;
using AmbesaSql.Blazor.Samples.Examples.Database;
using AmbesaSql.Blazor.Samples.Localization;

namespace AmbesaSql.Blazor.Samples.SiteTests;

public sealed class TextTests
{
    public static TheoryData<SiteLanguage> Languages() => new(Enum.GetValues<SiteLanguage>());

    [Theory]
    [MemberData(nameof(Languages))]
    public void Every_page_and_every_step_has_its_text(SiteLanguage language)
    {
        SampleText text = TextOf(language);

        Assert.Equal(SamplePaths.All.Order(), text.Pages.Keys.Order());
        Assert.Equal(ShopDatabase.Steps.Count, text.Steps.Count);
    }

    [Fact]
    public void Both_languages_fill_in_the_same_values()
    {
        SampleText english = TextOf(SiteLanguage.English);
        SampleText spanish = TextOf(SiteLanguage.Spanish);
        IEnumerable<PropertyInfo> texts = typeof(SampleText).GetProperties().Where(property => property.PropertyType == typeof(string));

        Assert.All(texts, text => Assert.Equal(ValuesIn((string)text.GetValue(english)!), ValuesIn((string)text.GetValue(spanish)!)));
    }

    private static SampleText TextOf(SiteLanguage language) => language == SiteLanguage.Spanish ? SpanishText.Create() : EnglishText.Create();

    private static int ValuesIn(string text) => text.Count(character => character == '{');
}
