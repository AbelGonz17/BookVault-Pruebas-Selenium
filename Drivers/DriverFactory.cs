using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace PruebasSelenium.Drivers;

/// <summary>
/// Crea instancias de ChromeDriver. Desde Selenium 4.6+ no hace falta descargar
/// el chromedriver.exe a mano: Selenium Manager lo resuelve solo según la
/// versión de Chrome instalada en la máquina.
/// </summary>
public static class DriverFactory
{
    public static IWebDriver CrearChromeDriver()
    {
        var opciones = new ChromeOptions();
        opciones.AddArgument("--start-maximized");
        opciones.AddArgument("--disable-notifications");
        // Descomentar para correr sin ventana visible (por ejemplo en CI):
        // opciones.AddArgument("--headless=new");

        // Habilita capturar la consola del navegador (console.error, console.warn,
        // excepciones de JS no manejadas) vía Driver.Manage().Logs, para poder
        // diagnosticar fallos sin depender de mirar la ventana en vivo.
        opciones.SetLoggingPreference(LogType.Browser, LogLevel.All);

        var driver = new ChromeDriver(opciones);
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(Utils.TestConfig.ImplicitWaitSeconds);
        return driver;
    }
}
