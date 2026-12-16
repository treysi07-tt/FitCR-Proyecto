using System;
using System.Linq;
using Microsoft.Data.Sqlite;
using FitCR.Interfaces;
using FitCR.Models.Usuarios;
using FitCR.Services;

namespace FitCR.Controllers
{
    /// <summary>
    /// Se encarga de registrar nuevos clientes
    /// desde la aplicación web.
    /// </summary>
    public class ControladorRegistroWeb
    {
        private readonly IRepositorioUsuarios repositorio;
        private readonly Contrasenas servicioContrasenas;

        /// <summary>
        /// Inicializa el controlador de registro.
        /// </summary>
        /// <param name="repositorioRecibido">Repositorio de usuarios.</param>
        public ControladorRegistroWeb(
            IRepositorioUsuarios repositorioRecibido)
        {
            repositorio = repositorioRecibido;
            servicioContrasenas = new Contrasenas();
        }

        /// <summary>
        /// Valida y registra un nuevo cliente.
        /// </summary>
        /// <param name="cliente">Datos del cliente.</param>
        /// <param name="contrasena">Contraseña ingresada.</param>
        /// <param name="confirmacion">Confirmación de la contraseña.</param>
        /// <param name="mensaje">Resultado del registro.</param>
        /// <returns>Verdadero si el registro fue exitoso.</returns>
        public bool RegistrarCliente(
            Cliente cliente,
            string contrasena,
            string confirmacion,
            out string mensaje)
        {
            mensaje = ValidarDatos(cliente, contrasena, confirmacion);

            if (mensaje != "")
            {
                return false;
            }

            if (repositorio.ExisteNombreUsuario(cliente.NombreUsuario))
            {
                mensaje = "El nombre de usuario ya está registrado.";
                return false;
            }

            cliente.ContrasenaHash =
                servicioContrasenas.GenerarHash(contrasena);

            cliente.FechaRegistro = DateTime.Now;
            cliente.Activo = true;
            cliente.DebeCambiarContrasena = false;

            try
            {
                repositorio.Agregar(cliente);
            }
            catch (SqliteException error)
                when (error.SqliteExtendedErrorCode == 2067)
            {
                mensaje = "El nombre de usuario ya está registrado.";
                return false;
            }

            mensaje = "Cliente registrado correctamente.";

            return true;
        }

        private static string ValidarDatos(
            Cliente cliente,
            string contrasena,
            string confirmacion)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nombre) ||
                cliente.Nombre.Length > 50)
            {
                return "Ingrese un nombre válido.";
            }

            if (string.IsNullOrWhiteSpace(cliente.NombreUsuario) ||
                cliente.NombreUsuario.Length > 50 ||
                cliente.NombreUsuario.Any(char.IsWhiteSpace))
            {
                return "Ingrese un nombre de usuario válido, sin espacios.";
            }

            if (cliente.Edad <= 0 || cliente.Edad > 120)
            {
                return "Ingrese una edad válida.";
            }

            if (cliente.Peso <= 0 ||
                cliente.Estatura <= 0 ||
                !double.IsFinite(cliente.Peso) ||
                !double.IsFinite(cliente.Estatura))
            {
                return "Ingrese un peso y una estatura válidos.";
            }

            if (string.IsNullOrWhiteSpace(contrasena) ||
                contrasena.Length < 15 ||
                contrasena.Length > 128)
            {
                return "La contraseña debe tener entre 8 y 15 caracteres.";
            }

            if (contrasena != confirmacion)
            {
                return "Las contraseñas no coinciden.";
            }

            return "";
        }
    }
}