namespace AmbesaSql.Blazor.Samples.Shared;

/// <summary>The code of the samples as it is in the repository, which the build puts inside the application.</summary>
public static class SampleSources
{
    public static string Read(string file)
    {
        using Stream source = typeof(SampleSources).Assembly.GetManifestResourceStream(file)
            ?? throw new FileNotFoundException($"The code of {file} is not in the application.");
        using StreamReader reader = new(source);
        return reader.ReadToEnd();
    }
}
