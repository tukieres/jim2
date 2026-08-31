using System.Net;
using System.Security.Claims;
using JoJosInventory.Classes;
using JoJosInventory.Web.Security;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace JoJosInventory.Web.Endpoints;

/// <summary>
/// Login y logout como endpoints, fuera del router de Blazor.
/// <para>
/// El motivo es concreto: escribir la cookie exige un <c>HttpContext</c> vivo, y eso solo
/// existe durante el renderizado estático. Pero el resto de la app necesita interactividad
/// <em>en el layout</em> — los proveedores de diálogos y snackbars de MudBlazor viven ahí, y
/// sin circuito no funcionan. Como el modo de render se fija para todo el router, no se puede
/// tener las dos cosas dentro de Blazor.
/// </para>
/// <para>
/// Así que la app entera va interactiva y estas dos páginas se sirven como HTML plano. Son un
/// formulario cada una; el coste de escribirlas a mano es menor que el de dejar el layout sin
/// interactividad.
/// </para>
/// </summary>
public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapGet("/login", (HttpContext ctx, IAntiforgery af, string? returnUrl) =>
        {
            // Si ya hay sesión, al inicio. Mostrar el formulario aquí lleva a un estado
            // confuso: se entra con otro usuario y la sesión anterior sigue siendo la buena.
            if (ctx.User.Identity?.IsAuthenticated == true)
            {
                return Results.Redirect("/");
            }
            return Results.Content(LoginPage(af.GetAndStoreTokens(ctx).RequestToken, returnUrl, null), "text/html");
        }).AllowAnonymous();

        app.MapPost("/login", async (HttpContext ctx, IAntiforgery af, BcLogin accounts) =>
        {
            IFormCollection form = await ctx.Request.ReadFormAsync();
            string username = form["username"].ToString();
            string password = form["password"].ToString();
            string? returnUrl = form["returnUrl"].ToString();

            AuthenticatedUser? user = accounts.Authenticate(username, password);
            if (user == null)
            {
                // Mismo mensaje para usuario inexistente y contraseña incorrecta: no confirma
                // qué usuarios existen.
                return Results.Content(
                    LoginPage(af.GetAndStoreTokens(ctx).RequestToken, returnUrl, "Usuario o contraseña incorrectos."),
                    "text/html");
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, user.Username),
                new(ClaimTypes.Email, user.Email),
            };
            // Un claim por código ACL, para poder exigirlos por separado en cada página.
            foreach (string code in user.AclCodes)
            {
                claims.Add(new Claim(Acl.ClaimType, code));
            }

            await ctx.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));

            // Solo destinos locales: una returnUrl absoluta permitiría redirigir fuera del sitio.
            string destino = !string.IsNullOrEmpty(returnUrl) && returnUrl.StartsWith('/') && !returnUrl.StartsWith("//")
                ? returnUrl : "/";
            return Results.Redirect(destino);
        }).AllowAnonymous();

        // POST y no GET: un /logout por GET lo dispara cualquier página ajena con un <img src>.
        app.MapPost("/logout", async (HttpContext ctx) =>
        {
            await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Redirect("/login");
        });
    }

    private static string LoginPage(string antiforgeryToken, string? returnUrl, string? error)
    {
        string errorHtml = error == null
            ? string.Empty
            : $"""<p class="login-error" role="alert">{WebUtility.HtmlEncode(error)}</p>""";

        return $"""
        <!DOCTYPE html>
        <html lang="es">
        <head>
          <meta charset="utf-8" />
          <meta name="viewport" content="width=device-width, initial-scale=1.0" />
          <title>Entrar — JoJos Inventory</title>
          <link rel="stylesheet" href="/app.css" />
        </head>
        <body>
          <div class="login-shell">
            <form method="post" action="/login" class="login-card">
              <h1>JoJos Inventory Management</h1>
              {errorHtml}
              <label for="username">Usuario</label>
              <input id="username" name="username" autocomplete="username" autofocus />
              <label for="password">Contraseña</label>
              <input id="password" name="password" type="password" autocomplete="current-password" />
              <input type="hidden" name="returnUrl" value="{WebUtility.HtmlEncode(returnUrl ?? "/")}" />
              <input type="hidden" name="__RequestVerificationToken" value="{antiforgeryToken}" />
              <button type="submit">Entrar</button>
            </form>
          </div>
        </body>
        </html>
        """;
    }
}
