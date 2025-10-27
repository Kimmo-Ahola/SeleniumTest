using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BrowserTests.SeleniumTests;

public class W3SchoolsTests : ChromeBaseTestSetup
{
    private const string UrlToTest = "https://www.w3schools.com/html/html_forms.asp";
    [Test]
    public void Test_Dummy_Form_Interactions()
    {
        _driver.Navigate().GoToUrl(UrlToTest);

        IWebElement cookieButton = _driver.FindElement(By.Id("accept-choices"));
        cookieButton.Click();

        IWebElement firstName = _driver.FindElement(By.Name("firstname"));
        firstName.Clear();
        firstName.SendKeys("John");

        IWebElement lastName = _driver.FindElement(By.Name("lastname"));
        lastName.Clear();
        lastName.SendKeys("Doe");

        Assert.Multiple(() =>
        {
            Assert.That(firstName.GetAttribute("value"), Is.EqualTo("John"));
            Assert.That(lastName.GetAttribute("value"), Is.EqualTo("Doe"));
        });

        WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));

        IWebElement submitButton = _driver.FindElement(By.CssSelector("input[type='submit'][value='Submit']"));
        IWebElement form = _driver.FindElement(By.TagName("form"));
        form.Submit();
    }
}
