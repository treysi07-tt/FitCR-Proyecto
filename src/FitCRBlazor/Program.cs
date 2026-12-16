using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using FitCRBlazor.Components;
using FitCRBlazor.Seguridad;
using FitCR.Data;
using FitCR.Interfaces;
using FitCR.Repositories;
using FitCR.Controllers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configuración de la base de datos
string carpeta = Path.Combine(
    Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData),
    "FitCR");

Directory.CreateDirectory(carpeta);

string rutaBaseDatos = Path.Combine(carpeta, "fitcr.db");

ConexionSqlite conexionSqlite = new ConexionSqlite(rutaBaseDatos);

InicializadorBaseDatos inicializador =
    new InicializadorBaseDatos(conexionSqlite);

inicializador.CrearTablas();

// Registro de servicios y controladores
builder.Services.AddSingleton(conexionSqlite);
builder.Services.AddScoped<IRepositorioUsuarios, RepositorioUsuariosSqlite>();
builder.Services.AddScoped<ControladorRegistroWeb>();
builder.Services.AddScoped<ControladorAccesoWeb>();

// Configuración de la autenticación
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.Cookie.Name = "FitCR.Sesion";
        opciones.Cookie.HttpOnly = true;
        opciones.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        opciones.Cookie.SameSite = SameSiteMode.Lax;
        opciones.LoginPath = "/";
        opciones.AccessDeniedPath = "/";
        opciones.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        opciones.SlidingExpiration = false;
        opciones.Events.OnValidatePrincipal = SesionWeb.ValidarSesion;
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddAntiforgery(opciones =>
{
    opciones.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

// Límite de intentos de ingreso por dirección IP
builder.Services.AddRateLimiter(opciones =>
{
    opciones.RejectionStatusCode = 429;

    opciones.AddPolicy("acceso", contexto =>
        RateLimitPartition.GetFixedWindowLimiter(
            contexto.Connection.RemoteIpAddress?.ToString() ?? "local",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

var app = builder.Build();

// Cuenta inicial solamente en ambiente de desarrollo
InicializadorAdministrador.CrearAdministradorPrueba(app);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.UseAntiforgery();

SesionWeb.ConfigurarEndpoints(app);

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

await app.RunAsync();
