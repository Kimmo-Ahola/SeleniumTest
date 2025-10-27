namespace BrowserTests.PlaywrightTests;

public class GoogleTests : PlaywrightBaseTestSetup
{
    protected override string URL => "https://www.google.com";

    [Test]
    public async Task ShouldOpenGoogleHomePage()
    {
        await _page.GotoAsync(URL);
        Assert.That(await _page.TitleAsync(), Does.Contain("Google"));
    }

    [Test]
    public async Task ShouldSearchForPlaywrightDocs()
    {
        await _page.GotoAsync(URL);

        var acceptButton = _page.Locator("button:has-text('Accept all')").First;
        if (await acceptButton.IsVisibleAsync())
            await acceptButton.ClickAsync();

        await _page.FillAsync("textarea[name='q']", "Playwright docs");

        await _page.PressAsync("textarea[name='q']", "Enter");

        await _page.WaitForSelectorAsync("#search");

        var title = await _page.TitleAsync();
        Assert.That(title, Does.Contain("Playwright docs").IgnoreCase);

        var firstResultText = await _page.InnerTextAsync("#search");
        Assert.That(firstResultText, Does.Contain("playwright.dev"));
    }

}
