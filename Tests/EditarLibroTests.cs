using NUnit.Framework;
using PruebasSelenium.Pages;

namespace PruebasSelenium.Tests;

/// <summary>
/// HU-04: Actualización de libro existente (Update).
/// </summary>
[TestFixture]
public class EditarLibroTests : BaseTest
{
    protected override string DescripcionDeLaPrueba() =>
        "HU-04 - Editar libro: actualizar título, precio y stock de un libro existente.";

    [Test]
    public void Editar_CaminoFeliz_ActualizaTituloPrecioYStock_SeReflejaEnElListado()
    {
        LoginComoAdministrador();
        var (tituloOriginal, _) = CrearLibroDePrueba("EditarFeliz");

        var listaPage = new BooksListPage(Driver);
        listaPage.Ir();
        listaPage.Buscar(tituloOriginal);
        listaPage.ClickEditarPorTitulo(tituloOriginal);

        var tituloNuevo = $"{tituloOriginal} Editado";

        var formPage = new BookFormModalPage(Driver);
        formPage.EsperarAbierto();
        formPage.EscribirTitulo(tituloNuevo);
        formPage.EscribirPrecio("99.50");
        formPage.EscribirStock("40");
        formPage.Guardar();
        formPage.EsperarCerrado();

        listaPage.Ir();
        listaPage.Buscar(tituloNuevo);
        Assert.That(listaPage.ExisteLibroPorTitulo(tituloNuevo), Is.True,
            "El título actualizado debió reflejarse en el listado.");

        var filaTexto = listaPage.ObtenerFilaPorTitulo(tituloNuevo);
        Assert.That(filaTexto, Does.Contain("99.50"), "El precio actualizado debió reflejarse en la fila.");
        Assert.That(filaTexto, Does.Contain("40"), "El stock actualizado debió reflejarse en la fila.");
    }

    [Test]
    public void Editar_Negativa_TituloVacio_RechazaElCambioYMantieneElOriginal()
    {
        LoginComoAdministrador();
        var (titulo, _) = CrearLibroDePrueba("EditarNegativa");

        var listaPage = new BooksListPage(Driver);
        listaPage.Ir();
        listaPage.Buscar(titulo);
        listaPage.ClickEditarPorTitulo(titulo);

        var formPage = new BookFormModalPage(Driver);
        formPage.EsperarAbierto();
        formPage.EscribirTitulo(string.Empty);
        formPage.Guardar();

        Assert.That(formPage.ErrorDeCampo("title"), Is.EqualTo("El título es obligatorio."),
            "Dejar el título vacío al editar debe mostrar el error de campo obligatorio.");

        formPage.Cancelar();
        formPage.EsperarCerrado();

        listaPage.Ir();
        listaPage.Buscar(titulo);
        Assert.That(listaPage.ExisteLibroPorTitulo(titulo), Is.True,
            "El libro debe conservar su título original, ya que la edición inválida no debió guardarse.");
    }

    [Test]
    public void Editar_Limite_ActualizaStockAMinimoYMaximoPermitido_SeGuardaCorrectamente()
    {
        LoginComoAdministrador();
        var (titulo, _) = CrearLibroDePrueba("EditarLimite");

        var listaPage = new BooksListPage(Driver);
        listaPage.Ir();
        listaPage.Buscar(titulo);
        listaPage.ClickEditarPorTitulo(titulo);

        var formPage = new BookFormModalPage(Driver);
        formPage.EsperarAbierto();
        // Límite mínimo de stock: 0.
        formPage.EscribirStock("0");
        formPage.Guardar();
        formPage.EsperarCerrado();

        listaPage.Ir();
        listaPage.Buscar(titulo);
        Assert.That(listaPage.ObtenerFilaPorTitulo(titulo), Does.Contain("0"),
            "El stock debió actualizarse al límite mínimo permitido (0).");

        listaPage.ClickEditarPorTitulo(titulo);
        formPage.EsperarAbierto();
        // Límite máximo de stock: 1000.
        formPage.EscribirStock("1000");
        formPage.Guardar();
        formPage.EsperarCerrado();

        listaPage.Ir();
        listaPage.Buscar(titulo);
        Assert.That(listaPage.ObtenerFilaPorTitulo(titulo), Does.Contain("1000"),
            "El stock debió actualizarse al límite máximo permitido (1000).");
    }
}
