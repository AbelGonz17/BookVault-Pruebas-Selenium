using OpenQA.Selenium;

namespace PruebasSelenium.Utils;

public static class ScreenshotHelper
{
    /// <summary>
    /// Toma una captura de pantalla y la guarda en Reportes/Capturas.
    /// Devuelve la ruta del archivo guardado, para adjuntarla al reporte HTML.
    /// </summary>
    public static string Capturar(IWebDriver driver, string nombreEscenario)
    {
        Directory.CreateDirectory(ExtentReportManager.CarpetaCapturas);

        var marcaDeTiempo = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
        var nombreArchivo = $"{Sanear(nombreEscenario)}_{marcaDeTiempo}.png";
        var rutaCompleta = Path.Combine(ExtentReportManager.CarpetaCapturas, nombreArchivo);

        var captura = ((ITakesScreenshot)driver).GetScreenshot();
        captura.SaveAsFile(rutaCompleta);

        return rutaCompleta;
    }

    private static string Sanear(string texto)
    {
        var caracteresInvalidos = Path.GetInvalidFileNameChars();
        var limpio = texto.Select(c => caracteresInvalidos.Contains(c) ? '_' : c).ToArray();
        return new string(limpio).Replace(' ', '_');
    }
}
