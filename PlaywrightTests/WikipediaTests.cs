using Microsoft.Playwright;

namespace BrowserTests.PlaywrightTests;

public class WikipediaTests : PlaywrightBaseTestSetup
{
    protected override string URL => "https://www.wikipedia.org";
    private static string ScreenshotFolder => Path.Combine(ProjectRoot, "Screenshots");
    private static string ScreenshotPath => Path.Combine(ScreenshotFolder, "wikipedia_home.png");
    [Test]
    public async Task ShouldOpenWikipediaAndTakeScreenshot()
    {
        Directory.CreateDirectory("Screenshots");

        await _page.GotoAsync(URL);

        await _page.WaitForSelectorAsync(".central-featured-logo");

        await _page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = ScreenshotPath,
            FullPage = true
        });

        var title = await _page.TitleAsync();
        Assert.That(title, Does.Contain("Wikipedia"));
    }
}