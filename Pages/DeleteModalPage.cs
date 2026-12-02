using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace PruebasSelenium.Pages;

public class DeleteModalPage(IWebDriver driver)
{
    private readonly IWebDriver _driver = driver;

    private readonly By _modal = By.CssSelector("[data-testid='delete-modal']");
    private readonly By _confirmBtn = By.CssSelector("[data-testid='confirm-delete-btn']");
    private readonly By _cancelBtn = By.CssSelector("[data-testid='cancel-delete-btn']");

    public void EsperarAbierto()
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(Utils.TestConfig.ExplicitWaitSeconds));
        wait.Until(d => d.FindElements(_modal).Count > 0);
    }

    public void EsperarCerrado()
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(Utils.TestConfig.ExplicitWaitSeconds));
        wait.Until(d => d.FindElements(_modal).Count == 0);
    }

    public void Confirmar() => _driver.FindElement(_confirmBtn).Click();

    public void Cancelar() => _driver.FindElement(_cancelBtn).Click();
}
