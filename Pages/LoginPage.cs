using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace PruebasSelenium.Pages;

public class LoginPage(IWebDriver driver)
{
    private readonly IWebDriver _driver = driver;

    private readonly By _email = By.CssSelector("[data-testid='login-email']");
    private readonly By _password = By.CssSelector("[data-testid='login-password']");
    private readonly By _submit = By.CssSelector("[data-testid='login-submit']");
    private readonly By _loginError = By.CssSelector("[data-testid='login-error']");
    private readonly By _errorEmail = By.CssSelector("[data-testid='error-email']");
    private readonly By _errorPassword = By.CssSelector("[data-testid='error-password']");

    public void Ir()
    {
        _driver.Navigate().GoToUrl($"{Utils.TestConfig.BaseUrl}/login");
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(Utils.TestConfig.ExplicitWaitSeconds));
        wait.Until(d => d.FindElements(_submit).Count > 0);
    }

    public void Login(string email, string password)
    {
        var campoEmail = _driver.FindElement(_email);
        campoEmail.Clear();
        campoEmail.SendKeys(email);

        var campoPassword = _driver.FindElement(_password);
        campoPassword.Clear();
        campoPassword.SendKeys(password);

        _driver.FindElement(_submit).Click();
    }

    public string EsperarMensajeErrorGeneral()
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(Utils.TestConfig.ExplicitWaitSeconds));
        return wait.Until(d => d.FindElement(_loginError)).Text;
    }

    public string EsperarErrorEmail()
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(Utils.TestConfig.ExplicitWaitSeconds));
        return wait.Until(d => d.FindElement(_errorEmail)).Text;
    }

    public string EsperarErrorPassword()
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(Utils.TestConfig.ExplicitWaitSeconds));
        return wait.Until(d => d.FindElement(_errorPassword)).Text;
    }

    public bool HayErrorPassword()
    {
        return _driver.FindElements(_errorPassword).Count > 0;
    }

    public void EsperarRedireccionAInventario()
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(Utils.TestConfig.ExplicitWaitSeconds));
        wait.Until(d => d.Url.Contains("/books", StringComparison.OrdinalIgnoreCase));
    }
}
