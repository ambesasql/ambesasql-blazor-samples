using AmbesaSql.Blazor.Samples.LocalSite;
using AmbesaSql.Blazor.Samples.LocalSite.MarkdownPages;

const string LOCAL_ADDRESS = "https://localhost:7175";
const string WRITE_PAGES = "pages";
const string WRITE_MARKDOWN = "markdown";

if (args is [WRITE_MARKDOWN, string publishedFolder])
{
    SiteMarkdown.WriteIn(publishedFolder);
    Console.WriteLine($"The pages of {publishedFolder} are written in Markdown too.");
}
else if (args.Contains(WRITE_PAGES))
{
    new SamplePageFiles(SamplePageFiles.FindSiteFolder(AppContext.BaseDirectory)).WriteAll();
    Console.WriteLine("Every sample has its page, made from the home page of its language.");
}
else
{
    await using LocalSiteServer server = await LocalSiteServer.StartAsync(LOCAL_ADDRESS, args.FirstOrDefault());
    Console.WriteLine($"The site is at {server.Address}. Press Ctrl+C to stop it.");
    await server.WaitUntilStoppedAsync();
}
