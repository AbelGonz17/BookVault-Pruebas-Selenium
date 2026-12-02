using NUnit.Framework;
using PruebasSelenium.Pages;

namespace PruebasSelenium.Tests;

/// <summary>
/// HU-02: Registro de nuevo libro (Create).
/// </summary>
[TestFixture]
public class CrearLibroTests : BaseTest
{
    protected override string DescripcionDeLaPrueba() =>
        "HU-02 - Crear libro: ISBN, título, autor, categoría, precio y stock.";

    [Test]
    public void Crear_CaminoFeliz_LibroApareceEnElListado()
    {
        LoginComoAdministrador();

        var sufijo = DateTime.Now.ToString("yyyyMMddHHmmssfff");
        var titulo = $"Libro Selenium {sufijo}";
        var isbn = sufijo.PadLeft(13, '1')[..13];

        var listaPage = new BooksListPage(Driver);
        listaPage.Ir();
        listaPage.ClickNuevoLibro();

        var formPage = new BookFormModalPage(Driver);
        formPage.EsperarAbierto();
        formPage.LlenarFormulario(isbn, titulo, "Autor de Prueba Automatizada", "Tecnología", "49.99", "25");
        formPage.Guardar();
        formPage.EsperarCerrado();

        listaPage.EsperarCargaTerminada();
        Assert.That(listaPage.ExisteLibroPorTitulo(titulo), Is.True,
            $"Se esperaba encontrar el libro '{titulo}' en el listado después de crearlo.");
    }

    [Test]
    public void Crear_Negativa_FormularioVacio_MuestraTodosLosErroresYNoCrea()
    {
        LoginComoAdministrador();

        var listaPage = new BooksListPage(Driver);
        listaPage.Ir();
        listaPage.ClickNuevoLibro();

        var formPage = new BookFormModalPage(Driver);
        formPage.EsperarAbierto();
        // Todos los campos se dejan vacíos a propósito; solo se hace clic en Guardar.
        formPage.Guardar();

        Assert.That(formPage.ErrorDeCampo("isbn"), Is.EqualTo("El ISBN es obligatorio."));
        Assert.That(formPage.ErrorDeCampo("title"), Is.EqualTo("El título es obligatorio."));
        Assert.That(formPage.ErrorDeCampo("author"), Is.EqualTo("El autor es obligatorio."));
        Assert.That(formPage.ErrorDeCampo("category"), Is.EqualTo("La categoría es obligatoria."));
        Assert.That(formPage.ErrorDeCampo("price"), Does.Contain("obligatorio"));
        Assert.That(formPage.ErrorDeCampo("stock"), Does.Contain("obligatorio"));
    }

    [Test]
    public void Crear_Limite_ValoresEnElLimiteMinimoValido_SeCreaCorrectamente()
    {
        LoginComoAdministrador();

        var sufijo = DateTime.Now.ToString("HHmmssfff");
        // isbn: exactamente 10 dígitos (mínimo permitido).
        var isbn = sufijo.PadLeft(10, '9')[..10];
        // título y autor: exactamente 3 caracteres (mínimo permitido).
        var titulo = $"L{sufijo[..2]}";
        var autor = "Abc";

        var listaPage = new BooksListPage(Driver);
        listaPage.Ir();
        listaPage.ClickNuevoLibro();

        var formPage = new BookFormModalPage(Driver);
        formPage.EsperarAbierto();
        // precio 0.01 (mínimo) y stock 0 (mínimo).
        formPage.LlenarFormulario(isbn, titulo, autor, "Otro", "0.01", "0");
        formPage.Guardar();
        formPage.EsperarCerrado();

        listaPage.EsperarCargaTerminada();
        Assert.That(listaPage.ExisteLibroPorTitulo(titulo), Is.True,
            "Con datos exactamente en el límite mínimo permitido (ISBN de 10 dígitos, título y autor de 3 caracteres, precio 0.01 y stock 0), el libro debió crearse sin error.");
    }
}
