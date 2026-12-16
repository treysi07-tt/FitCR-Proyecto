using FitCRBlazor.Components;
using FitCR.Data;
using FitCR.Interfaces;
using FitCR.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

string carpeta = Path.Combine(
    Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData),
    "FitCR");

Directory.CreateDirectory(carpeta);

string rutaBaseDatos = Path.Combine(carpeta, "fitcr.db");

ConexionSqlite conexionSqlite =
    new ConexionSqlite(rutaBaseDatos);

InicializadorBaseDatos inicializador =
    new InicializadorBaseDatos(conexionSqlite);

inicializador.CrearTablas();

builder.Services.AddSingleton(conexionSqlite);
builder.Services.AddScoped<IRepositorioUsuarios,
    RepositorioUsuariosSqlite>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
