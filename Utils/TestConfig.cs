using Microsoft.Extensions.Configuration;

namespace PruebasSelenium.Utils;

/// <summary>
/// Carga appsettings.json una sola vez y expone los valores de configuración
/// usados por las pruebas (URL base, credenciales de demo, tiempos de espera).
/// </summary>
public static class TestConfig
{
    private static readonly IConfigurationRoot Configuracion = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
        .Build();

    public static string BaseUrl => Configuracion["BaseUrl"] ?? "http://localhost:5173";

    public static string AdminEmail => Configuracion["AdminEmail"] ?? "admin@bookvault.com";

    public static string AdminPassword => Configuracion["AdminPassword"] ?? "Admin1234";

    public static int ImplicitWaitSeconds =>
        int.TryParse(Configuracion["ImplicitWaitSeconds"], out var valor) ? valor : 5;

    public static int ExplicitWaitSeconds =>
        int.TryParse(Configuracion["ExplicitWaitSeconds"], out var valor) ? valor : 20;
}
