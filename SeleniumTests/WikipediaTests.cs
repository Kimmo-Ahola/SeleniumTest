using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BrowserTests.SeleniumTests;

public class WikipediaTests : ChromeBaseTestSetup
{
    private const string UrlToTest = "https://en.wikipedia.org/";
    [Test]
    public void Test_That_Search_Bar_Works()
    {
        _driver.Navigate().GoToUrl(UrlToTest);

        IWebElement searchInput = _driver.FindElement(By.Name("search"));

        WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));
        wait.Until(d => searchInput.Displayed);

        searchInput = _driver.FindElement(By.Name("search"));

        string input = "Selenium (software)";

        searchInput.SendKeys(input);
        searchInput.SendKeys(Keys.Enter);


        WebDriverWait wait_2 = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
        wait_2.Until(d => d.Url.Contains("Selenium"));
        var newUrl = _driver.Url;

        StringAssert.Contains("Selenium", newUrl);
    }

    [Test]
    public void Test_Css_Of_Search_Bar()
    {
        _driver.Navigate().GoToUrl(UrlToTest);

        IWebElement searchInput = _driver.FindElement(By.Name("search"));

        string fontSize = searchInput.GetCssValue("font-size");
        string backgroundColor = searchInput.GetCssValue("background-color");

        Console.WriteLine($"Search bar font size: {fontSize}");
        Console.WriteLine($"Search bar background color: {backgroundColor}");

        Assert.IsNotEmpty(fontSize);
        Assert.IsNotEmpty(backgroundColor);
    }

    [Test]
    public void Test_Clearing_And_Typing_In_Search_Bar()
    {
        _driver.Navigate().GoToUrl(UrlToTest);

        IWebElement searchInput = _driver.FindElement(By.Name("search"));
        searchInput.SendKeys("Python");
        Assert.That(searchInput.GetAttribute("value"), Is.EqualTo("Python"));

        searchInput.Clear();
        searchInput.SendKeys("JavaScript");
        Assert.That(searchInput.GetAttribute("value"), Is.EqualTo("JavaScript"));
    }
}