using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Data.Sqlite;
using FitCR.Data;
using FitCR.Repositories;
using FitCR.Models.Usuarios;
using FitCR.Services;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas de almacenamiento y consulta de usuarios en SQLite.
    /// </summary>
    [TestClass]
    public class RepositorioUsuariosSqliteTest
    {
        private readonly string rutaBaseDatos;
        private readonly ConexionSqlite conexion;
        private readonly RepositorioUsuariosSqlite repositorio;

        /// <summary>
        /// Prepara una base de datos temporal para las pruebas.
        /// </summary>
        public RepositorioUsuariosSqliteTest()
        {
            rutaBaseDatos = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid() + ".db");

            conexion = new ConexionSqlite(rutaBaseDatos);

            repositorio = new RepositorioUsuariosSqlite(conexion);
        }

        /// <summary>
        /// Crea las tablas antes de ejecutar cada prueba.
        /// </summary>
        [TestInitialize]
        public void PrepararBaseDatos()
        {
            InicializadorBaseDatos inicializador =
                new InicializadorBaseDatos(conexion);

            inicializador.CrearTablas();
        }

        /// <summary>
        /// Elimina la base de datos temporal después de cada prueba.
        /// </summary>
        [TestCleanup]
        public void EliminarBaseDatos()
        {
            using SqliteConnection baseDatos = conexion.CrearConexion();

            SqliteConnection.ClearPool(baseDatos);

            if (File.Exists(rutaBaseDatos))
            {
                File.Delete(rutaBaseDatos);
            }
        }

        private static Cliente CrearCliente(string nombreUsuario)
        {
            Contrasenas servicio = new Contrasenas();

            return new Cliente
            {
                Nombre = "Marta",
                NombreUsuario = nombreUsuario,
                Edad = 25,
                Peso = 65,
                Estatura = 1.65,
                FechaRegistro = DateTime.Now,
                ContrasenaHash = servicio.GenerarHash("Prueba123")
            };
        }

        /// <summary>
        /// Comprueba que un cliente pueda guardarse y consultarse.
        /// </summary>
        [TestMethod]
        public void AgregarCliente_DatosCorrectos_GuardaCliente()
        {
            Cliente cliente = CrearCliente("Marta123");

            repositorio.Agregar(cliente);

            Usuario? resultado =
                repositorio.BuscarPorNombreUsuario("Marta123");

            Assert.IsNotNull(resultado);
            Assert.AreEqual("Marta", resultado.Nombre);
            Assert.AreEqual("Marta123", resultado.NombreUsuario);
            Assert.IsTrue(resultado.Id > 0);
            Assert.IsInstanceOfType<Cliente>(resultado);
        }

        /// <summary>
        /// Comprueba que el nombre de usuario distinga
        /// entre mayúsculas y minúsculas.
        /// </summary>
        [TestMethod]
        public void BuscarUsuario_RespetaMayusculas()
        {
            Cliente cliente = CrearCliente("Marta123");

            repositorio.Agregar(cliente);

            Assert.IsTrue(
                repositorio.ExisteNombreUsuario("Marta123"));

            Assert.IsFalse(
                repositorio.ExisteNombreUsuario("marta123"));

            Assert.IsNull(
                repositorio.BuscarPorNombreUsuario("marta123"));

            Cliente segundoCliente = CrearCliente("marta123");

            repositorio.Agregar(segundoCliente);

            Assert.IsTrue(
                repositorio.ExisteNombreUsuario("marta123"));

            Assert.AreNotEqual(cliente.Id, segundoCliente.Id);
        }

        /// <summary>
        /// Comprueba que no se puedan registrar dos usuarios
        /// con exactamente el mismo nombre de usuario.
        /// </summary>
        [TestMethod]
        public void AgregarCliente_UsuarioRepetido_NoPermiteRegistro()
        {
            Cliente cliente = CrearCliente("Marta123");
            Cliente duplicado = CrearCliente("Marta123");

            repositorio.Agregar(cliente);

            Assert.ThrowsExactly<SqliteException>(
                () => repositorio.Agregar(duplicado));
        }
    }
}