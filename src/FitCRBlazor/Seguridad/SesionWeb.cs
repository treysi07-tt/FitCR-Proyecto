using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using FitCR.Controllers;
using FitCR.Interfaces;
using FitCR.Models.Usuarios;

namespace FitCRBlazor.Seguridad
{
    /// <summary>
    /// Gestiona el inicio, la validación y el cierre de las sesiones web.
    /// </summary>
    public static class SesionWeb
    {
        /// <summary>
        /// Configura las direcciones que reciben los formularios de sesión.
        /// </summary>
        /// <param name="app">Aplicación web de FitCR.</param>
        public static void ConfigurarEndpoints(WebApplication app)
        {
            app.MapPost("/sesion/iniciar", IniciarSesion)
                .RequireRateLimiting("acceso");

            app.MapPost("/sesion/cerrar", CerrarSesion)
                .RequireAuthorization();
        }

        /// <summary>
        /// Comprueba que el usuario de la cookie sigue activo
        /// y conserva sus permisos actuales.
        /// </summary>
        /// <param name="contexto">Contexto de validación de la cookie.</param>
        public static async Task ValidarSesion(CookieValidatePrincipalContext contexto)
        {
            string? nombreUsuario = contexto.Principal?.FindFirstValue(ClaimTypes.Name);
            string? id = contexto.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            string? rol = contexto.Principal?.FindFirstValue(ClaimTypes.Role);

            IRepositorioUsuarios repositorio = contexto.HttpContext.RequestServices
                .GetRequiredService<IRepositorioUsuarios>();

            Usuario? usuario = null;

            if (!string.IsNullOrEmpty(nombreUsuario))
            {
                usuario = repositorio.BuscarPorNombreUsuario(nombreUsuario);
            }

            if (usuario == null || !usuario.Activo ||
                usuario.DebeCambiarContrasena ||
                !string.Equals(usuario.NombreUsuario, nombreUsuario, StringComparison.Ordinal) ||
                usuario.Id.ToString(CultureInfo.InvariantCulture) != id ||
                usuario.ObtenerTipoUsuario() != rol)
            {
                contexto.RejectPrincipal();

                await contexto.HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme);
            }
        }

        private static async Task<IResult> IniciarSesion(
            HttpContext contexto,
            IAntiforgery antiforgery,
            ControladorAccesoWeb controlador)
        {
            // Se valida el token que acompaña el formulario.
            if (!contexto.Request.HasFormContentType ||
                !await antiforgery.IsRequestValidAsync(contexto))
            {
                return Results.BadRequest("Formulario inválido.");
            }

            IFormCollection formulario = await contexto.Request.ReadFormAsync();

            string tipo = formulario["tipo"].ToString();
            string nombreUsuario = formulario["nombreUsuario"].ToString();
            string contrasena = formulario["contrasena"].ToString();

            string tipoAcceso = ObtenerTipoAcceso(tipo);

            if (tipoAcceso == "")
            {
                return Results.Redirect("/");
            }

            string rutaAcceso = "/acceso/" + tipo;

            if (nombreUsuario.Length > 50 || contrasena.Length > 128)
            {
                return Results.Redirect(rutaAcceso + "?error=1");
            }

            Usuario? usuario = controlador.IniciarSesion(
                nombreUsuario, contrasena, tipoAcceso);

            if (usuario == null)
            {
                return Results.Redirect(rutaAcceso + "?error=1");
            }

            if (usuario.DebeCambiarContrasena)
            {
                // No se concede una sesión normal hasta cambiar la contraseña.
                return Results.Redirect(rutaAcceso + "?error=cambio");
            }

            List<Claim> datosUsuario = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    usuario.Id.ToString(CultureInfo.InvariantCulture)),
                new Claim(ClaimTypes.Name, usuario.NombreUsuario),
                new Claim(ClaimTypes.Role, usuario.ObtenerTipoUsuario())
            };

            ClaimsIdentity identidad = new ClaimsIdentity(
                datosUsuario, CookieAuthenticationDefaults.AuthenticationScheme);

            await contexto.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidad),
                new AuthenticationProperties { IsPersistent = false });

            return Results.Redirect("/panel");
        }

        private static string ObtenerTipoAcceso(string tipo)
        {
            switch (tipo)
            {
                case "cliente":
                    return "Cliente";
                case "entrenador":
                    return "Entrenador";
                case "administrador":
                    return "Administrador";
                default:
                    return "";
            }
        }

        private static async Task<IResult> CerrarSesion(
            HttpContext contexto,
            IAntiforgery antiforgery)
        {
            if (!contexto.Request.HasFormContentType ||
                !await antiforgery.IsRequestValidAsync(contexto))
            {
                return Results.BadRequest("Formulario inválido.");
            }

            await contexto.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return Results.Redirect("/");
        }
    }
}
