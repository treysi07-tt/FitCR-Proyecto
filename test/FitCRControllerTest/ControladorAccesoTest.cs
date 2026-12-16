using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using FitCR.Controllers;
using FitCR.Interfaces;
using FitCR.Models.Usuarios;
using FitCR.Services;
using System.Collections.Generic;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas unitarias del controlador de acceso.
    /// </summary>
    [TestClass]
    public class ControladorAccesoTest
    {
        /// <summary>
        /// Comprueba que un cliente pueda iniciar sesión
        /// cuando sus credenciales son correctas.
        /// </summary>
        [TestMethod]
        public void IniciarSesion_DatosCorrectos_RetornaCliente()
        {
            Contrasenas servicio = new Contrasenas();

            Cliente cliente = new Cliente
            {
                Id = 1,
                Nombre = "Marta",
                NombreUsuario = "Marta123",
                Edad = 25,
                ContrasenaHash = servicio.GenerarHash("Prueba123")
            };

            Mock<IRepositorio<Cliente>> clientes = new();
            Mock<IRepositorio<EntrenadorPersonal>> personales = new();
            Mock<IRepositorio<EntrenadorGimnasio>> gimnasio = new();

            clientes.Setup(r => r.ObtenerTodos())
                .Returns(new List<Cliente> { cliente });

            personales.Setup(r => r.ObtenerTodos())
                .Returns(new List<EntrenadorPersonal>());

            gimnasio.Setup(r => r.ObtenerTodos())
                .Returns(new List<EntrenadorGimnasio>());

            ControladorAcceso controlador = new ControladorAcceso(
                clientes.Object,
                personales.Object,
                gimnasio.Object
            );

            Usuario? resultado = controlador.IniciarSesion(
                "Marta123",
                "Prueba123"
            );

            Assert.IsNotNull(resultado);
            Assert.AreEqual("Marta123", resultado.NombreUsuario);
        }
    }
}
