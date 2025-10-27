using Microsoft.Playwright;

namespace BrowserTests.PlaywrightTests;

public abstract class PlaywrightBaseTestSetup
{
    protected IPlaywright _playwright;
    protected IBrowser _browser;
    protected IPage _page;
    protected IBrowserContext _context;

    protected abstract string URL { get; }
    protected static string ProjectRoot => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\"));

    [SetUp]
    public async Task Setup()
    {
        _playwright = await Playwright.CreateAsync();

        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false,
            Channel = "chrome",
        });

        _context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            Locale = "en-GB"
        });

        

        _page = await _context.NewPageAsync();

        await _page.SetViewportSizeAsync(1920, 1080);
    }

    [TearDown]
    public async Task TearDown()
    {
        await _context.CloseAsync();
        await _browser.CloseAsync();
        _playwright.Dispose();
    }
}
