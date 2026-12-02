using NUnit.Framework;
using PruebasSelenium.Pages;

namespace PruebasSelenium.Tests;

/// <summary>
/// HU-05: Eliminación de libro (Delete).
/// </summary>
[TestFixture]
public class EliminarLibroTests : BaseTest
{
    protected override string DescripcionDeLaPrueba() =>
        "HU-05 - Eliminar libro: confirmación y cancelación del modal de borrado.";

    [Test]
    public void Eliminar_CaminoFeliz_ConfirmaYElLibroDesaparece()
    {
        LoginComoAdministrador();
        var (titulo, _) = CrearLibroDePrueba("EliminarFeliz");

        var listaPage = new BooksListPage(Driver);
        listaPage.Ir();
        listaPage.Buscar(titulo);
        listaPage.ClickEliminarPorTitulo(titulo);

        var deleteModal = new DeleteModalPage(Driver);
        deleteModal.EsperarAbierto();
        deleteModal.Confirmar();
        deleteModal.EsperarCerrado();

        listaPage.Ir();
        listaPage.Buscar(titulo);
        Assert.That(listaPage.HayEstadoVacio(), Is.True,
            "Tras confirmar la eliminación, el libro ya no debió aparecer en el listado.");
    }

    [Test]
    public void Eliminar_Negativa_CancelaYElLibroPermanece()
    {
        LoginComoAdministrador();
        var (titulo, _) = CrearLibroDePrueba("EliminarNegativa");

        var listaPage = new BooksListPage(Driver);
        listaPage.Ir();
        listaPage.Buscar(titulo);
        listaPage.ClickEliminarPorTitulo(titulo);

        var deleteModal = new DeleteModalPage(Driver);
        deleteModal.EsperarAbierto();
        deleteModal.Cancelar();
        deleteModal.EsperarCerrado();

        listaPage.Ir();
        listaPage.Buscar(titulo);
        Assert.That(listaPage.ExisteLibroPorTitulo(titulo), Is.True,
            "Al cancelar la eliminación, el libro debió permanecer en el listado.");
    }

    [Test]
    public void Eliminar_Limite_EliminaTodosLosLibrosDeUnaBusqueda_QuedaEnEstadoVacio()
    {
        LoginComoAdministrador();

        // Prefijo único para esta corrida, así solo se borran libros propios
        // de esta prueba y no se toca el resto del inventario.
        var prefijo = $"EliminarLimite_{DateTime.Now:HHmmssfff}";
        CrearLibroDePrueba(prefijo);
        CrearLibroDePrueba(prefijo);
        CrearLibroDePrueba(prefijo);

        var listaPage = new BooksListPage(Driver);
        listaPage.Ir();
        listaPage.Buscar(prefijo);
        Assert.That(listaPage.EsperarCantidadDeFilas(3), Is.EqualTo(3),
            "Deben existir los 3 libros recién creados antes de empezar a eliminarlos.");

        var deleteModal = new DeleteModalPage(Driver);
        while (listaPage.ContarFilasVisibles() > 0)
        {
            listaPage.ClickPrimerBotonEliminarVisible();
            deleteModal.EsperarAbierto();
            deleteModal.Confirmar();
            deleteModal.EsperarCerrado();
            listaPage.Buscar(prefijo);
        }

        Assert.That(listaPage.HayEstadoVacio(), Is.True,
            "Al eliminar todos los libros de la búsqueda, debe quedar el estado vacío.");
        Assert.That(listaPage.TotalLibros(), Is.EqualTo(0),
            "El contador de libros visibles debe quedar en 0 tras eliminar todos los resultados de la búsqueda.");
    }
}
