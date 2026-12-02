using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace PruebasSelenium.Pages;

public class BooksListPage(IWebDriver driver)
{
    private readonly IWebDriver _driver = driver;

    private readonly By _search = By.CssSelector("[data-testid='search-input']");
    private readonly By _filterCategory = By.CssSelector("[data-testid='filter-category']");
    private readonly By _clearFiltersBtn = By.CssSelector("[data-testid='clear-filters-btn']");
    private readonly By _newBookBtn = By.CssSelector("[data-testid='new-book-btn']");
    private readonly By _table = By.CssSelector("[data-testid='books-table']");
    private readonly By _emptyState = By.CssSelector("[data-testid='empty-state']");
    private readonly By _totalBooks = By.CssSelector("[data-testid='total-books']");
    private readonly By _toast = By.CssSelector("[data-testid='toast-message']");
    private readonly By _rows = By.CssSelector("[data-testid='books-table'] tbody tr");

    public void Ir()
    {
        _driver.Navigate().GoToUrl($"{Utils.TestConfig.BaseUrl}/books");
        EsperarCargaTerminada();
    }

    /// <summary>
    /// Espera a que termine la carga del inventario: o aparece la tabla, o
    /// aparece el estado vacío. Nunca espera solo a que exista un contenedor
    /// genérico que también esté presente durante el "Cargando...".
    /// </summary>
    public void EsperarCargaTerminada()
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(Utils.TestConfig.ExplicitWaitSeconds));
        wait.Until(d => d.FindElements(_table).Count > 0 || d.FindElements(_emptyState).Count > 0);
    }

    public void Buscar(string texto)
    {
        // La app dispara una petición GET /api/books?search=... en cada
        // evento "input" (sin debounce). Si se escribe el texto letra por
        // letra con SendKeys, se disparan tantas peticiones como caracteres
        // tenga el texto, y como nada garantiza el orden en que resuelven,
        // una respuesta "vieja" (de un texto parcial) puede llegar después
        // que la del texto completo y dejar la tabla con resultados de una
        // búsqueda a medio escribir. Por eso se fija el valor completo de
        // una sola vez por JavaScript y se dispara un único evento "input".
        var campo = _driver.FindElement(_search);
        var valorJs = (texto ?? string.Empty).Replace("\\", "\\\\").Replace("'", "\\'");
        ((IJavaScriptExecutor)_driver).ExecuteScript(
            $"arguments[0].value = '{valorJs}'; " +
            "arguments[0].dispatchEvent(new Event('input', { bubbles: true }));",
            campo);
        EsperarCargaTerminada();
    }

    public void LimpiarFiltros()
    {
        _driver.FindElement(_clearFiltersBtn).Click();
        EsperarCargaTerminada();
    }

    public void ClickNuevoLibro()
    {
        _driver.FindElement(_newBookBtn).Click();
    }

    public int ContarFilasVisibles()
    {
        return _driver.FindElements(_rows).Count;
    }

    /// <summary>
    /// Espera (con reintentos) a que la cantidad de filas visibles sea
    /// exactamente la esperada, y la devuelve. La búsqueda es asíncrona
    /// (fetchBooks de la app), así que el primer "render" tras escribir en
    /// el buscador puede todavía reflejar el resultado anterior durante
    /// unos milisegundos; en vez de asumir que ya se estabilizó, se espera
    /// explícitamente a que llegue al valor esperado.
    /// </summary>
    public int EsperarCantidadDeFilas(int cantidadEsperada)
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(Utils.TestConfig.ExplicitWaitSeconds));
        try
        {
            wait.Until(d => d.FindElements(_rows).Count == cantidadEsperada);
        }
        catch (WebDriverTimeoutException)
        {
            // Se deja que el valor real (no el esperado) llegue a la
            // aserción del test, para que el mensaje de fallo muestre el
            // número real encontrado en vez de ocultar el problema.
        }

        return ContarFilasVisibles();
    }

    public bool HayEstadoVacio()
    {
        return _driver.FindElements(_emptyState).Count > 0;
    }

    public int TotalLibros()
    {
        var texto = _driver.FindElement(_totalBooks).Text.Trim();
        return int.TryParse(texto, out var valor) ? valor : -1;
    }

    public bool ExisteLibroPorTitulo(string titulo)
    {
        var localizador = By.XPath($"//table[@data-testid='books-table']//strong[normalize-space(text())='{titulo}']");
        try
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(Utils.TestConfig.ExplicitWaitSeconds));
            wait.Until(d => d.FindElements(localizador).Count > 0);
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public string ObtenerFilaPorTitulo(string titulo)
    {
        var fila = FilaDelLibro(titulo);
        return fila.Text;
    }

    public void ClickEditarPorTitulo(string titulo)
    {
        var fila = FilaDelLibro(titulo);
        fila.FindElement(By.CssSelector("button[data-testid^='edit-book-']")).Click();
    }

    public void ClickEliminarPorTitulo(string titulo)
    {
        var fila = FilaDelLibro(titulo);
        fila.FindElement(By.CssSelector("button[data-testid^='delete-book-']")).Click();
    }

    /// <summary>
    /// Hace clic en el botón "Eliminar" de la primera fila visible de la
    /// tabla (útil para vaciar un resultado de búsqueda fila por fila).
    /// Reintenta si el elemento queda obsoleto ("stale") porque la tabla se
    /// volvió a renderizar entre que se encontró el botón y que se le dio clic.
    /// </summary>
    public void ClickPrimerBotonEliminarVisible()
    {
        var localizador = By.CssSelector("[data-testid='books-table'] tbody tr button[data-testid^='delete-book-']");
        const int maxIntentos = 3;
        for (var intento = 1; intento <= maxIntentos; intento++)
        {
            try
            {
                _driver.FindElement(localizador).Click();
                return;
            }
            catch (StaleElementReferenceException)
            {
                if (intento == maxIntentos)
                {
                    throw;
                }
            }
        }
    }

    public string EsperarToast()
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(Utils.TestConfig.ExplicitWaitSeconds));
        return wait.Until(d => d.FindElement(_toast)).Text;
    }

    private IWebElement FilaDelLibro(string titulo)
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(Utils.TestConfig.ExplicitWaitSeconds));
        return wait.Until(d => d.FindElement(
            By.XPath($"//table[@data-testid='books-table']//strong[normalize-space(text())='{titulo}']/ancestor::tr")));
    }
}
