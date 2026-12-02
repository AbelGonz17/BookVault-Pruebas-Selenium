using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace PruebasSelenium.Pages;

/// <summary>
/// Representa el modal de Crear/Editar libro (BookFormModal.vue).
/// </summary>
public class BookFormModalPage(IWebDriver driver)
{
    private readonly IWebDriver _driver = driver;

    private readonly By _modal = By.CssSelector("[data-testid='book-modal']");
    private readonly By _isbn = By.CssSelector("[data-testid='book-isbn']");
    private readonly By _title = By.CssSelector("[data-testid='book-title']");
    private readonly By _author = By.CssSelector("[data-testid='book-author']");
    private readonly By _category = By.CssSelector("[data-testid='book-category']");
    private readonly By _price = By.CssSelector("[data-testid='book-price']");
    private readonly By _stock = By.CssSelector("[data-testid='book-stock']");
    private readonly By _saveBtn = By.CssSelector("[data-testid='save-book-btn']");
    private readonly By _cancelBtn = By.CssSelector("[data-testid='cancel-book-btn']");
    private readonly By _formError = By.CssSelector("[data-testid='form-error']");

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

    public void EscribirIsbn(string valor) => Escribir(_isbn, valor);
    public void EscribirTitulo(string valor) => Escribir(_title, valor);
    public void EscribirAutor(string valor) => Escribir(_author, valor);
    public void EscribirPrecio(string valor) => Escribir(_price, valor);
    public void EscribirStock(string valor) => Escribir(_stock, valor);

    public void SeleccionarCategoria(string categoria)
    {
        var select = new SelectElement(_driver.FindElement(_category));
        select.SelectByText(categoria);
    }

    public void LlenarFormulario(string isbn, string titulo, string autor, string categoria, string precio, string stock)
    {
        EscribirIsbn(isbn);
        EscribirTitulo(titulo);
        EscribirAutor(autor);
        SeleccionarCategoria(categoria);
        EscribirPrecio(precio);
        EscribirStock(stock);
    }

    public void Guardar()
    {
        _driver.FindElement(_saveBtn).Click();
    }

    public void Cancelar()
    {
        _driver.FindElement(_cancelBtn).Click();
    }

    public string ErrorDeCampo(string nombreCampo)
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(Utils.TestConfig.ExplicitWaitSeconds));
        var localizador = By.CssSelector($"[data-testid='error-{nombreCampo}']");
        return wait.Until(d => d.FindElement(localizador)).Text;
    }

    public bool HayErrorDeCampo(string nombreCampo)
    {
        return _driver.FindElements(By.CssSelector($"[data-testid='error-{nombreCampo}']")).Count > 0;
    }

    public string EsperarErrorGeneral()
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(Utils.TestConfig.ExplicitWaitSeconds));
        return wait.Until(d => d.FindElement(_formError)).Text;
    }

    private void Escribir(By localizador, string valor)
    {
        var campo = _driver.FindElement(localizador);
        campo.Clear();
        if (!string.IsNullOrEmpty(valor))
        {
            campo.SendKeys(valor);
            return;
        }

        // Selenium's Clear() no siempre dispara el evento "input" que Vue
        // necesita para enterarse de que el campo quedó vacío (v-model se
        // queda con el valor anterior). Para dejar el campo realmente vacío
        // a ojos de Vue, se limpia por JavaScript y se dispara el evento a mano.
        ((IJavaScriptExecutor)_driver).ExecuteScript(
            "arguments[0].value = ''; " +
            "arguments[0].dispatchEvent(new Event('input', { bubbles: true })); " +
            "arguments[0].dispatchEvent(new Event('change', { bubbles: true }));",
            campo);
    }
}
