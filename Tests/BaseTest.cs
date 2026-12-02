using AventStack.ExtentReports;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using System.Threading;
using PruebasSelenium.Drivers;
using PruebasSelenium.Pages;
using PruebasSelenium.Utils;

namespace PruebasSelenium.Tests;

/// <summary>
/// Clase base de la que heredan todas las clases de pruebas. Crea el driver
/// antes de cada prueba, toma una captura al final de cada escenario (pase
/// o falle), vuelca la consola del navegador si falló, y cierra el navegador.
/// </summary>
[TestFixture]
public abstract class BaseTest
{
    protected IWebDriver Driver { get; private set; } = null!;

    [SetUp]
    public void ConfigurarPrueba()
    {
        ExtentReportManager.IniciarTest(TestContext.CurrentContext.Test.Name, DescripcionDeLaPrueba());
        Driver = DriverFactory.CrearChromeDriver();
    }

    // Se ejecuta una vez al terminar todas las pruebas de cada clase (Login,
    // Crear, Listar, Editar, Eliminar). Sin esto, ExtentReports arma el
    // reporte en memoria pero nunca lo escribe a disco: Reportes/reporte.html
    // no llega a existir.
    [OneTimeTearDown]
    public void EscribirReporteFinal()
    {
        ExtentReportManager.Flush();
    }

    [TearDown]
    public void FinalizarPrueba()
    {
        var resultado = TestContext.CurrentContext.Result.Outcome.Status;
        var nombre = TestContext.CurrentContext.Test.Name;

        try
        {
            var rutaCaptura = ScreenshotHelper.Capturar(Driver, nombre);

            if (resultado == TestStatus.Passed)
            {
                ExtentReportManager.TestEnCurso.Pass("Escenario completado correctamente.")
                    .AddScreenCaptureFromPath(rutaCaptura);
            }
            else
            {
                var mensaje = TestContext.CurrentContext.Result.Message ?? "La prueba no pasó.";
                ExtentReportManager.TestEnCurso.Fail(mensaje)
                    .AddScreenCaptureFromPath(rutaCaptura);

                VolcarConsolaDelNavegador(nombre);
            }
        }
        finally
        {
            Driver.Quit();
            Driver.Dispose();
        }
    }

    /// <summary>
    /// Navega a /login e inicia sesión como administrador. Lo usan todas las
    /// pruebas de CRUD, que necesitan estar autenticadas antes de empezar.
    /// </summary>
    protected void LoginComoAdministrador()
    {
        var loginPage = new LoginPage(Driver);
        loginPage.Ir();
        loginPage.Login(TestConfig.AdminEmail, TestConfig.AdminPassword);
        loginPage.EsperarRedireccionAInventario();
    }

    /// <summary>
    /// Crea un libro de prueba con datos válidos mínimos, para que las
    /// pruebas de listar/editar/eliminar tengan un registro propio y no
    /// dependan de datos que ya existan en la base de datos. Debe llamarse
    /// ya logueado como administrador y con el inventario abierto. Devuelve
    /// el título único generado.
    /// </summary>
    // Contador atómico para que dos llamadas muy seguidas a CrearLibroDePrueba
    // (por ejemplo, varias en el mismo milisegundo dentro de un bucle) nunca
    // generen el mismo ISBN y choquen con el error de "ISBN duplicado".
    private static int _contadorLibrosDePrueba;

    protected (string Titulo, string Isbn) CrearLibroDePrueba(string? prefijo = null)
    {
        var secuencia = Interlocked.Increment(ref _contadorLibrosDePrueba);
        var sufijo = DateTime.Now.ToString("yyyyMMddHHmmssfff");
        var titulo = $"{prefijo ?? "LibroSelenium"} {sufijo}-{secuencia}";
        // ISBN numérico de 13 dígitos: combina el sufijo de tiempo con un
        // contador incremental para garantizar unicidad incluso si dos
        // libros se crean dentro del mismo milisegundo.
        var isbn = $"{sufijo}{secuencia}".PadLeft(13, '0');
        isbn = isbn[^13..];

        var listaPage = new BooksListPage(Driver);
        listaPage.Ir();
        listaPage.ClickNuevoLibro();

        var formPage = new BookFormModalPage(Driver);
        formPage.EsperarAbierto();
        formPage.LlenarFormulario(isbn, titulo, "Autor de Prueba Selenium", "Ficción", "25.00", "10");
        formPage.Guardar();
        formPage.EsperarCerrado();

        return (titulo, isbn);
    }

    /// <summary>
    /// Texto corto que describe el escenario, para que aparezca en el reporte.
    /// Cada clase de pruebas lo sobreescribe si quiere algo más específico.
    /// </summary>
    protected virtual string DescripcionDeLaPrueba() => GetType().Name;

    /// <summary>
    /// Guarda en un .txt (junto a Reportes/Capturas) todo lo que el navegador
    /// haya escrito en su consola (console.error, console.warn, excepciones
    /// de JS no capturadas) hasta el momento del fallo. Requiere que
    /// DriverFactory haya habilitado el logging de "browser" en ChromeOptions.
    /// </summary>
    private void VolcarConsolaDelNavegador(string nombreEscenario)
    {
        try
        {
            var entradas = Driver.Manage().Logs.GetLog(LogType.Browser);
            var marcaDeTiempo = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
            var rutaArchivo = Path.Combine(
                ExtentReportManager.CarpetaCapturas,
                $"{nombreEscenario}_{marcaDeTiempo}_console.txt");

            using var escritor = new StreamWriter(rutaArchivo, append: false);
            if (entradas.Count == 0)
            {
                escritor.WriteLine("(La consola del navegador no registró ninguna entrada.)");
            }
            else
            {
                foreach (var entrada in entradas)
                {
                    escritor.WriteLine($"[{entrada.Level}] {entrada.Timestamp:O} - {entrada.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            TestContext.WriteLine($"No se pudo volcar la consola del navegador: {ex.Message}");
        }
    }
}
