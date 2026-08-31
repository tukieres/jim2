using JoJosInventory.Classes;

namespace JoJosInventory.Web.Data;

/// <summary>
/// Resuelve la cadena de conexión, prefiriendo la configuración.
/// <para>
/// El escritorio la baja de un endpoint HTTP en claro y la descifra con una clave AES
/// compilada en el binario (<see cref="EncryptionHelper"/>). Eso funciona para una app que
/// se instala en máquinas conocidas, pero un servidor web no debería depender de un servicio
/// externo para arrancar, ni llevar la clave dentro del ejecutable.
/// </para>
/// <para>
/// Así que aquí la fuente preferida es <c>ConnectionStrings:JoJosInventory</c> — appsettings,
/// variable de entorno o user-secrets. El descifrado remoto queda solo como respaldo para no
/// obligar a configurar nada antes de la primera ejecución, y para poder retirarlo una vez
/// que la configuración esté puesta en el servidor.
/// </para>
/// </summary>
public class ConnectionStringProvider
{
    private readonly IConfiguration config;
    private readonly ILogger<ConnectionStringProvider> log;
    private string? cached;

    public ConnectionStringProvider(IConfiguration config, ILogger<ConnectionStringProvider> log)
    {
        this.config = config;
        this.log = log;
    }

    public string Get()
    {
        if (cached != null) { return cached; }

        string? fromConfig = config.GetConnectionString("JoJosInventory");
        if (!string.IsNullOrWhiteSpace(fromConfig))
        {
            cached = fromConfig;
            return cached;
        }

        string? url = config["Database:CredentialsUrl"];
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new InvalidOperationException(
                "No hay cadena de conexión. Configure ConnectionStrings:JoJosInventory " +
                "o Database:CredentialsUrl.");
        }

        log.LogWarning(
            "Cadena de conexión obtenida de {Url} y descifrada con la clave del binario. " +
            "Configure ConnectionStrings:JoJosInventory para no depender de ese endpoint.", url);

        string? cipher = UtilityClass.GetApiDataAsync(url).GetAwaiter().GetResult();
        if (string.IsNullOrWhiteSpace(cipher))
        {
            throw new InvalidOperationException($"No se pudo obtener la cadena de conexión de {url}.");
        }

        cached = EncryptionHelper.DecryptString(cipher.Trim());
        return cached;
    }
}
