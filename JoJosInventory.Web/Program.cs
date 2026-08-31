using JoJosInventory.Classes;
using JoJosInventory.Data;
using JoJosInventory.Web.Components;
using JoJosInventory.Web.Data;
using JoJosInventory.Web.Endpoints;
using JoJosInventory.Web.Security;
using Microsoft.AspNetCore.Authentication.Cookies;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpContextAccessor();

// --------------------------------------------------------------- capa de datos
//
// DbSingleton y los Bc* van SCOPED: una instancia (y una conexión) por petición. Registrarlos
// como singleton reproduciría el problema del escritorio — una conexión y una transacción
// ambiental compartidas por todos los usuarios a la vez.
//
// LookUp va SINGLETON porque solo cachea datos de referencia (categorías, ciudades, tipos de
// status). Como un singleton no puede depender de un servicio scoped, se le da su propia
// instancia de DbSingleton en vez de tomarla del contenedor.

builder.Services.AddSingleton<ConnectionStringProvider>();

builder.Services.AddScoped(sp =>
    new DbSingleton(sp.GetRequiredService<ConnectionStringProvider>().Get()));

builder.Services.AddSingleton(sp =>
    new LookUp(new DbSingleton(sp.GetRequiredService<ConnectionStringProvider>().Get())));

builder.Services.AddScoped(sp => new BcLogin(sp.GetRequiredService<DbSingleton>()));
builder.Services.AddScoped(sp => new BcCustomerOrder(sp.GetRequiredService<DbSingleton>()));
builder.Services.AddScoped(sp => new BcManufactureOrder(sp.GetRequiredService<DbSingleton>()));
builder.Services.AddScoped(sp => new BcCrud(sp.GetRequiredService<DbSingleton>(), sp.GetRequiredService<LookUp>()));
builder.Services.AddScoped(sp => new BcCustomers(sp.GetRequiredService<DbSingleton>(), sp.GetRequiredService<LookUp>()));
builder.Services.AddScoped(sp => new BcPrinted(sp.GetRequiredService<DbSingleton>(), sp.GetRequiredService<LookUp>()));
builder.Services.AddScoped(sp => new BcRaw(sp.GetRequiredService<DbSingleton>(), sp.GetRequiredService<LookUp>()));
builder.Services.AddScoped(sp => new BcReports(sp.GetRequiredService<DbSingleton>(), sp.GetRequiredService<LookUp>()));
builder.Services.AddScoped(sp => new BcUsers(sp.GetRequiredService<DbSingleton>(), sp.GetRequiredService<LookUp>()));

// ------------------------------------------------------- autenticación y permisos

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/denied";
        options.ExpireTimeSpan = TimeSpan.FromHours(12);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
    });

builder.Services.AddAuthorizationBuilder()
    // Por defecto hay que estar autenticado: una página sin [Authorize] explícito no queda
    // abierta por olvido.
    .SetFallbackPolicy(new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

// Una policy por código ACL. Cada página declara la suya.
foreach (string code in Acl.All)
{
    builder.Services.AddAuthorizationBuilder()
        .AddPolicy(code, policy => policy.RequireClaim(Acl.ClaimType, code));
}

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
