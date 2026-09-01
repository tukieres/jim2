# Desplegar la web en IIS

El servidor (`15.204.8.66` público, `10.26.48.28` en ZeroTier) es la misma máquina donde corre
SQL Server, así que la aplicación llega a la base sin salir del equipo.

## 1. Requisitos en el servidor (una sola vez)

**ASP.NET Core 8 Hosting Bundle.** Es lo que le enseña a IIS a ejecutar la aplicación. Sin esto
IIS devuelve HTTP 500.31 o 502.5.

Descarga: <https://dotnet.microsoft.com/download/dotnet/8.0> → *Hosting Bundle* (Windows).
Después del instalador:

```powershell
net stop was /y
net start w3svc
iisreset
```

**Protocolo WebSocket.** Blazor Server mantiene un websocket por usuario; sin esto la página
carga pero no responde a nada.

```powershell
Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebSockets
```

Comprobar que el bundle quedó instalado:

```powershell
dotnet --list-runtimes | Select-String "AspNetCore.App 8"
```

## 2. Publicar (en la máquina de desarrollo)

```powershell
dotnet publish JoJosInventory.Web\JoJosInventory.Web.csproj -p:PublishProfile=IISProfile
```

La salida queda en `JoJosInventory.Web\bin\Release\net8.0\publish-iis\`. Es esa carpeta
completa la que se copia al servidor, por ejemplo a `C:\inetpub\jojosweb`.

## 3. Crear el sitio en IIS

En el Administrador de IIS:

1. **Grupo de aplicaciones** nuevo, por ejemplo `JoJosWeb`:
   - Versión de .NET CLR: **Sin código administrado** (la aplicación se ejecuta fuera de IIS)
   - Canalización: Integrada
2. **Sitio web** nuevo apuntando a `C:\inetpub\jojosweb`, usando ese grupo de aplicaciones.

## 4. La cadena de conexión

Sin esto la aplicación arranca igual, pero cae al mismo mecanismo que el escritorio: descarga
la cadena por HTTP sin cifrar y la descifra con una clave escrita en el código. En un servidor
no conviene dejarlo así.

Como variable de entorno del grupo de aplicaciones — el doble guion bajo es la sintaxis de .NET
para configuración anidada:

```
ConnectionStrings__JoJosInventory = Server=10.26.48.28;Database=jojosInventory;User Id=jim;Password=<la clave>;TrustServerCertificate=true;
```

En IIS: *Grupos de aplicaciones → JoJosWeb → Configuración avanzada → Variables de entorno*.

La alternativa es un `appsettings.Production.json` junto al ejecutable, pero entonces la clave
queda en un archivo de texto en el servidor; la variable de entorno es preferible.

## 5. HTTPS

`Program.cs` fuerza la redirección a HTTPS. Si el sitio se publica solo por HTTP, IIS lo
redirige a un puerto que no existe y la página no carga. Dos salidas:

- **Recomendada:** enlazar el sitio a HTTPS con un certificado y dejar la redirección puesta.
- **Provisional:** comentar `app.UseHttpsRedirection();` en `Program.cs` y volver a publicar.

Que la aplicación quede accesible desde internet o solo desde la red interna es una decisión
aparte. La cookie de sesión va marcada `HttpOnly` y `SameSite=Strict`, pero sin HTTPS viaja en
claro junto con las credenciales del formulario de login.

## 6. Comprobar

1. Abrir el sitio: debe redirigir a `/login`.
2. Entrar con un usuario real. El menú debe mostrar solo las secciones de su rol.
3. Ir directo a una sección que ese usuario no tenga: debe salir "Sin permiso", no la página.

Si algo falla, activar el log: en `web.config`, poner `stdoutLogEnabled="true"` y revisar
`.\logs\stdout`. Volver a dejarlo en `false` después — crece sin límite.

## Antes de que lo use gente de verdad

Todo se probó contra una base de prueba reconstruida, con datos de ejemplo y un usuario. Vale
la pena una pasada contra un respaldo de producción, comparando pantalla contra pantalla con el
escritorio, sobre todo en órdenes de manufactura y de cliente.

---

# Estado real del despliegue (31-08-2026)

Ya está hecho en el servidor. Lo que sigue documenta cómo quedó, no lo que hay que hacer.

## Lo que está montado

| Qué | Valor |
|---|---|
| Carpeta | `C:\inetpub\jim` |
| Sitio IIS | `jim` |
| Grupo de aplicaciones | `jim` — *No Managed Code*, `loadUserProfile=true`, sin reciclado periódico |
| Enlaces | `*:8080:` y `*:80:jim.jojo-s.com` |
| Cadena de conexión | variable de entorno del pool `ConnectionStrings__JoJosInventory` |

`loadUserProfile` no es opcional: sin perfil, DataProtection no persiste las claves y cada
reciclado del pool invalida todas las cookies de sesión.

La cadena de conexión va como variable del pool y **no** en `appsettings.json`, para que no
viaje en el repositorio ni en la carpeta publicada. Apunta a `localhost` porque SQL Server
corre en la misma máquina.

## Convivencia con lo que ya había

El servidor ya servía dos sitios y ninguno se tocó:

- `jojos` → `*:80:jojo-s.com`, `www.jojo-s.com` y sus equivalentes en 443
- `ApiCredential` → `*:80:api.jojo-s.com` y `15.204.8.66:80:`

Ese último enlace por IP es el catch-all del puerto 80: una petición a la IP sin host header
conocido cae ahí. `jim` no interfiere porque solo responde a su propio host header.

**El API de credenciales es crítico**: de él depende el arranque de la app de escritorio en
todas las máquinas. Cualquier trabajo sobre IIS tiene que contar con eso.

## Cuidado con `iisreset` en sesión remota

`iisreset /restart` lanzado dentro de una sesión de PowerShell remota falla a medias: detiene
IIS y luego no puede reiniciarlo, porque la propia sesión depende del servicio que acaba de
parar. Deja los sitios caídos. Usar en su lugar:

```powershell
Start-Service WAS; Start-Service W3SVC
Get-Website | Start-Website
```

## Redespliegue

IIS mantiene bloqueados los DLL mientras la aplicación corre. El procedimiento es:

1. Crear `C:\inetpub\jim\app_offline.htm` (cualquier contenido) y esperar unos segundos
2. Copiar la carpeta `publish-iis` encima
3. Borrar `app_offline.htm`
4. `Restart-WebAppPool -Name jim`

## Lo que falta

1. **DNS.** Hace falta un registro A `jim.jojo-s.com` → `15.204.8.66`. No hay comodín, así que
   hoy el sitio solo responde si se fuerza la cabecera `Host`.
2. **HTTPS.** El sitio va por HTTP en claro y las contraseñas son MD5: la contraseña viaja sin
   cifrar por la red. Hay que emitir un certificado para `jim.jojo-s.com`, añadir el enlace
   443 y poner `Https:Redirect` a `true` en la configuración.
3. **Puerto 8080.** No hay regla de firewall que lo permita desde fuera; solo sirve dentro del
   servidor. Es deliberado: el acceso real es por el 80 con host header, una vez exista el DNS.
