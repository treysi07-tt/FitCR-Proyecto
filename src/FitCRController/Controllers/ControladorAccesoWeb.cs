using System;
using FitCR.Interfaces;
using FitCR.Models.Usuarios;
using FitCR.Services;

namespace FitCR.Controllers
{
    /// <summary>
    /// Controla la validación de credenciales
    /// de los usuarios de la aplicación web.
    /// </summary>
    public class ControladorAccesoWeb
    {
        private readonly IRepositorioUsuarios repositorio;
        private readonly Contrasenas servicioContrasenas;

        /// <summary>
        /// Inicializa el controlador de acceso.
        /// </summary>
        /// <param name="repositorioRecibido">Repositorio de usuarios.</param>
        public ControladorAccesoWeb(
            IRepositorioUsuarios repositorioRecibido)
        {
            repositorio = repositorioRecibido;
            servicioContrasenas = new Contrasenas();
        }

        /// <summary>
        /// Valida las credenciales y el tipo de acceso seleccionado.
        /// </summary>
        /// <param name="nombreUsuario">Nombre de usuario ingresado.</param>
        /// <param name="contrasena">Contraseña ingresada.</param>
        /// <param name="tipoAcceso">Tipo de acceso seleccionado.</param>
        /// <returns>Usuario validado o null si los datos son incorrectos.</returns>
        public Usuario? IniciarSesion(
            string nombreUsuario,
            string contrasena,
            string tipoAcceso)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                string.IsNullOrEmpty(contrasena))
            {
                return null;
            }

            Usuario? usuario =
                repositorio.BuscarPorNombreUsuario(nombreUsuario);

            if (usuario == null || !usuario.Activo)
            {
                return null;
            }

            if (!string.Equals(usuario.NombreUsuario,
                nombreUsuario, StringComparison.Ordinal))
            {
                return null;
            }

            if (!ValidarTipoAcceso(usuario, tipoAcceso))
            {
                return null;
            }

            if (!servicioContrasenas.VerificarContrasena(
                contrasena, usuario.ContrasenaHash))
            {
                return null;
            }

            return usuario;
        }

        private static bool ValidarTipoAcceso(
            Usuario usuario,
            string tipoAcceso)
        {
            switch (tipoAcceso)
            {
                case "Cliente":
                    return usuario is Cliente;

                case "Entrenador":
                    return usuario is Entrenador;

                case "Administrador":
                    return usuario is Administrador;

                default:
                    return false;
            }
        }
    }
}
