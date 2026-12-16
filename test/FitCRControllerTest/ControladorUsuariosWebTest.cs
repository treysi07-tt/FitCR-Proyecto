using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using FitCR.Controllers;
using FitCR.Interfaces;
using FitCR.Models.Usuarios;
using FitCR.Services;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas unitarias del registro y acceso web.
    /// </summary>
    [TestClass]
    public class ControladorUsuariosWebTest
    {
        /// <summary>
        /// Comprueba diferentes casos de registro de clientes.
        /// </summary>
        /// <param name="existe">Indica si el usuario ya existe.</param>
        /// <param name="confirmacion">Confirmación de contraseña.</param>
        /// <param name="esperado">Resultado esperado del registro.</param>
        [TestMethod]
        [DataRow(false, "ClaveDePrueba12345", true)]
        [DataRow(true, "ClaveDePrueba12345", false)]
        [DataRow(false, "OtraClave", false)]
        public void RegistrarCliente_ValidarDatos(
            bool existe,
            string confirmacion,
            bool esperado)
        {
            Mock<IRepositorioUsuarios> repositorio = new();

            repositorio.Setup(r =>
                r.ExisteNombreUsuario("Marta123"))
                .Returns(existe);

            ControladorRegistroWeb controlador =
                new ControladorRegistroWeb(repositorio.Object);

            Cliente cliente = new Cliente
            {
                Nombre = "Marta",
                NombreUsuario = "Marta123",
                Edad = 25,
                Peso = 65,
                Estatura = 1.65
            };

            string contrasena = "ClaveDePrueba12345";

            bool resultado = controlador.RegistrarCliente(
                cliente,
                contrasena,
                confirmacion,
                out string mensaje);

            Assert.AreEqual(esperado, resultado);

            if (esperado)
            {
                repositorio.Verify(r => r.Agregar(cliente),
                    Times.Once());

                Assert.AreNotEqual(
                    contrasena, cliente.ContrasenaHash);
            }
            else
            {
                repositorio.Verify(
                    r => r.Agregar(It.IsAny<Usuario>()),
                    Times.Never());
            }
        }

        /// <summary>
        /// Comprueba las credenciales, el rol y el estado del usuario.
        /// </summary>
        /// <param name="nombreUsuario">Usuario ingresado.</param>
        /// <param name="contrasena">Contraseña ingresada.</param>
        /// <param name="tipoAcceso">Tipo de acceso seleccionado.</param>
        /// <param name="activo">Estado de la cuenta.</param>
        /// <param name="esperado">Resultado esperado.</param>
        [TestMethod]
        [DataRow("Marta123", "ClaveDePrueba12345", "Cliente", true, true)]
        [DataRow("marta123", "ClaveDePrueba12345", "Cliente", true, false)]
        [DataRow("Marta123", "Incorrecta", "Cliente", true, false)]
        [DataRow("Marta123", "ClaveDePrueba12345", "Administrador", true, false)]
        [DataRow("Marta123", "ClaveDePrueba12345", "Cliente", false, false)]
        public void IniciarSesion_ValidarCredenciales(
            string nombreUsuario,
            string contrasena,
            string tipoAcceso,
            bool activo,
            bool esperado)
        {
            Contrasenas servicio = new Contrasenas();

            Cliente cliente = new Cliente
            {
                Id = 1,
                Nombre = "Marta",
                NombreUsuario = "Marta123",
                Activo = activo,
                ContrasenaHash =
                    servicio.GenerarHash("ClaveDePrueba12345")
            };

            Mock<IRepositorioUsuarios> repositorio = new();

            repositorio.Setup(r =>
                r.BuscarPorNombreUsuario("Marta123"))
                .Returns(cliente);

            ControladorAccesoWeb controlador =
                new ControladorAccesoWeb(repositorio.Object);

            Usuario? resultado = controlador.IniciarSesion(
                nombreUsuario,
                contrasena,
                tipoAcceso);

            Assert.AreEqual(esperado, resultado != null);
        }
    }
}
