using NUnit.Framework;
using PruebasSelenium.Pages;

namespace PruebasSelenium.Tests;

/// <summary>
/// HU-03: Consulta y búsqueda de libros (Read).
/// </summary>
[TestFixture]
public class ListarLibrosTests : BaseTest
{
    protected override string DescripcionDeLaPrueba() =>
        "HU-03 - Listar y consultar libros: búsqueda por título/autor y filtro por categoría.";

    [Test]
    public void Listar_CaminoFeliz_BuscaPorTituloYEncuentraElLibroCreado()
    {
        LoginComoAdministrador();
        var (titulo, _) = CrearLibroDePrueba("ListarFeliz");

        var listaPage = new BooksListPage(Driver);
        listaPage.Ir();
        listaPage.Buscar(titulo);

        Assert.That(listaPage.ExisteLibroPorTitulo(titulo), Is.True,
            "La búsqueda por el título exacto debió encontrar el libro recién creado.");
        Assert.That(listaPage.EsperarCantidadDeFilas(1), Is.EqualTo(1),
            "Al buscar por un título único, debe mostrarse exactamente una fila.");
    }

    [Test]
    public void Listar_Negativa_BusquedaSinCoincidencias_MuestraEstadoVacio()
    {
        LoginComoAdministrador();

        var listaPage = new BooksListPage(Driver);
        listaPage.Ir();
        listaPage.Buscar($"TextoQueNoExisteJamas_{Guid.NewGuid():N}");

        Assert.That(listaPage.HayEstadoVacio(), Is.True,
            "Una búsqueda sin coincidencias debe mostrar el estado vacío.");
        Assert.That(listaPage.TotalLibros(), Is.EqualTo(0),
            "El contador de libros visibles debe quedar en 0 cuando no hay coincidencias.");
    }

    [Test]
    public void Listar_Limite_BusquedaDeUnSoloCaracterYLimpiarFiltros_RestauraElListadoCompleto()
    {
        LoginComoAdministrador();
        CrearLibroDePrueba("ListarLimite");

        var listaPage = new BooksListPage(Driver);
        listaPage.Ir();
        var totalSinFiltrar = listaPage.TotalLibros();

        // Caso límite: búsqueda de un solo carácter (debe seguir funcionando,
        // sin exigir un mínimo de longitud).
        listaPage.Buscar("L");
        Assert.That(listaPage.TotalLibros(), Is.GreaterThan(0),
            "Una búsqueda de un solo carácter no debe fallar ni quedar vacía si hay coincidencias.");

        // Limpiar filtros debe restaurar el listado completo original.
        listaPage.LimpiarFiltros();
        Assert.That(listaPage.TotalLibros(), Is.EqualTo(totalSinFiltrar),
            "Limpiar filtros debe restaurar el listado completo, igual al que había antes de buscar.");
    }
}
