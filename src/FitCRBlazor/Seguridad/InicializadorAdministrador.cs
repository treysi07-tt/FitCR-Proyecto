using FitCR.Interfaces;
using FitCR.Models.Usuarios;
using FitCR.Services;

namespace FitCRBlazor.Seguridad
{
    /// <summary>
    /// Permite preparar una cuenta de administrador de prueba
    /// en el ambiente local de desarrollo.
    /// </summary>
    public static class InicializadorAdministrador
    {
        /// <summary>
        /// Crea una cuenta inicial si se proporcionan las variables
        /// de entorno necesarias y el usuario no existe.
        /// </summary>
        /// <param name="app">Aplicación web de FitCR.</param>
        public static void CrearAdministradorPrueba(WebApplication app)
        {
            if (!app.Environment.IsDevelopment())
            {
                return;
            }

            string? nombreUsuario = Environment.GetEnvironmentVariable("FITCR_ADMIN_USUARIO");
            string? contrasena = Environment.GetEnvironmentVariable("FITCR_ADMIN_CLAVE");

            if (string.IsNullOrEmpty(nombreUsuario) && string.IsNullOrEmpty(contrasena))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                nombreUsuario.Length > 50 ||
                nombreUsuario.Any(char.IsWhiteSpace) ||
                string.IsNullOrWhiteSpace(contrasena) ||
                contrasena.Length < 15 || contrasena.Length > 128)
            {
                throw new InvalidOperationException(
                    "El usuario inicial o la contraseña de prueba no son válidos.");
            }

            using IServiceScope alcance = app.Services.CreateScope();

            IRepositorioUsuarios repositorio = alcance.ServiceProvider
                .GetRequiredService<IRepositorioUsuarios>();

            Usuario? existente = repositorio.BuscarPorNombreUsuario(nombreUsuario);

            if (existente != null)
            {
                if (existente is not Administrador)
                {
                    throw new InvalidOperationException(
                        "El usuario inicial ya existe con otro tipo de cuenta.");
                }

                return;
            }

            Contrasenas servicio = new Contrasenas();

            Administrador administrador = new Administrador
            {
                Nombre = "Administrador de prueba",
                NombreUsuario = nombreUsuario,
                Edad = 30,
                ContrasenaHash = servicio.GenerarHash(contrasena),
                Activo = true,
                DebeCambiarContrasena = false
            };

            repositorio.Agregar(administrador);
        }
    }
}
