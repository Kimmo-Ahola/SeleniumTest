using OpenQA.Selenium.Chrome;

namespace SeleniumTest;

public abstract class ChromeBaseTestSetup
{
    internal ChromeDriver _driver;
    [SetUp]
    public void Setup()
    {
        _driver = new ChromeDriver();
        _driver.Manage().Window.Maximize();
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Dispose();
    }
}
