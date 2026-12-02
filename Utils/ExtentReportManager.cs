using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace PruebasSelenium.Utils;

/// <summary>
/// Envuelve ExtentReports en una única instancia estática para toda la corrida
/// de pruebas: un solo reporte HTML (Reportes/reporte.html) con el resultado
/// de cada escenario y sus capturas de pantalla.
/// </summary>
public static class ExtentReportManager
{
    private static readonly Lock CandadoInicializacion = new();
    private static ExtentReports? _reportes;
    private static readonly AsyncLocal<ExtentTest?> TestActual = new();

    public static string CarpetaReportes => Path.Combine(AppContext.BaseDirectory, "Reportes");

    public static string CarpetaCapturas => Path.Combine(AppContext.BaseDirectory, "Reportes", "Capturas");

    public static ExtentTest TestEnCurso => TestActual.Value
        ?? throw new InvalidOperationException("No hay un ExtentTest activo. ¿Olvidaste llamar a IniciarTest?");

    public static void Inicializar()
    {
        lock (CandadoInicializacion)
        {
            if (_reportes is not null)
            {
                return;
            }

            Directory.CreateDirectory(CarpetaReportes);
            Directory.CreateDirectory(CarpetaCapturas);

            var rutaReporte = Path.Combine(CarpetaReportes, "reporte.html");
            var reporter = new ExtentSparkReporter(rutaReporte);
            reporter.Config.DocumentTitle = "BookVault - Pruebas Automatizadas con Selenium";
            reporter.Config.ReportName = "Login + CRUD de Libros";

            _reportes = new ExtentReports();
            _reportes.AttachReporter(reporter);
            _reportes.AddSystemInfo("Proyecto", "BookVault");
            _reportes.AddSystemInfo("Materia", "Programacion III - Tarea 4");
        }
    }

    public static void IniciarTest(string nombre, string descripcion)
    {
        Inicializar();
        TestActual.Value = _reportes!.CreateTest(nombre, descripcion);
    }

    public static void Flush()
    {
        _reportes?.Flush();
    }
}
