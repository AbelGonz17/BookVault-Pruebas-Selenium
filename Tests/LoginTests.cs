using NUnit.Framework;
using PruebasSelenium.Pages;
using PruebasSelenium.Utils;

namespace PruebasSelenium.Tests;

/// <summary>
/// HU-01: Inicio de sesión de usuario.
/// </summary>
[TestFixture]
public class LoginTests : BaseTest
{
    protected override string DescripcionDeLaPrueba() =>
        "HU-01 - Inicio de sesión: correo y contraseña de administrador.";

    [Test]
    public void Login_CaminoFeliz_CredencialesValidas_RedirigeAlInventario()
    {
        var loginPage = new LoginPage(Driver);
        loginPage.Ir();
        loginPage.Login(TestConfig.AdminEmail, TestConfig.AdminPassword);

        loginPage.EsperarRedireccionAInventario();

        Assert.That(Driver.Url, Does.Contain("/books"),
            "Tras un login válido, se debe redirigir al inventario de libros.");
    }

    [Test]
    public void Login_Negativa_ContrasenaIncorrecta_MuestraMensajeDeError()
    {
        var loginPage = new LoginPage(Driver);
        loginPage.Ir();
        loginPage.Login(TestConfig.AdminEmail, "ContraseñaIncorrecta123");

        var mensaje = loginPage.EsperarMensajeErrorGeneral();

        Assert.That(mensaje, Is.EqualTo("Correo o contraseña incorrectos."),
            "Con credenciales incorrectas se debe mostrar el mensaje de error del backend.");
        Assert.That(Driver.Url, Does.Contain("/login"),
            "No se debe redirigir al inventario si el login falló.");
    }

    [Test]
    public void Login_Limite_ContrasenaDeCincoVsSeisCaracteres_ValidaElMinimoPermitido()
    {
        var loginPage = new LoginPage(Driver);

        // Límite inválido: 5 caracteres (mínimo permitido es 6). Debe
        // bloquearse en el propio formulario, sin llegar a pegarle al backend.
        loginPage.Ir();
        loginPage.Login(TestConfig.AdminEmail, "12345");
        var errorCorto = loginPage.EsperarErrorPassword();
        Assert.That(errorCorto, Is.EqualTo("La contraseña debe tener al menos 6 caracteres."),
            "Una contraseña de 5 caracteres debe rechazarse por longitud mínima.");
        Assert.That(Driver.Url, Does.Contain("/login"),
            "El formulario no debió enviarse con una contraseña demasiado corta.");

        // Límite válido: exactamente 6 caracteres. Ya no debe haber error de
        // longitud; la petición sí llega al backend (y falla por credenciales,
        // ya que "123456" no es la contraseña real, pero eso confirma que la
        // validación de longitud mínima quedó satisfecha).
        loginPage.Ir();
        loginPage.Login(TestConfig.AdminEmail, "123456");
        Assert.That(loginPage.HayErrorPassword(), Is.False,
            "Una contraseña de exactamente 6 caracteres no debe marcarse como inválida por longitud.");
        var mensajeBackend = loginPage.EsperarMensajeErrorGeneral();
        Assert.That(mensajeBackend, Is.EqualTo("Correo o contraseña incorrectos."),
            "Al pasar la validación de longitud, la petición debió llegar al backend.");
    }
}
