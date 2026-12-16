using Microsoft.Data.Sqlite;

namespace FitCR.Data
{
    /// <summary>
    /// Se encarga de crear las tablas necesarias para
    /// el funcionamiento de la base de datos de FitCR.
    /// </summary>
    public class InicializadorBaseDatos
    {
        private readonly ConexionSqlite conexion;

        /// <summary>
        /// Inicializa la clase con la conexión a la base de datos.
        /// </summary>
        /// <param name="conexionRecibida">
        /// Conexión que se utilizará para crear las tablas.
        /// </param>
        public InicializadorBaseDatos(ConexionSqlite conexionRecibida)
        {
            conexion = conexionRecibida;
        }

        /// <summary>
        /// Crea las tablas de usuarios, clientes y entrenadores
        /// en caso de que todavía no existan.
        /// </summary>
        public void CrearTablas()
        {
            using SqliteConnection baseDatos = conexion.CrearConexion();

            baseDatos.Open();

            using SqliteCommand comando = baseDatos.CreateCommand();

            comando.CommandText = @"
                CREATE TABLE IF NOT EXISTS Usuarios (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL,
                    NombreUsuario TEXT COLLATE BINARY NOT NULL UNIQUE,
                    Edad INTEGER NOT NULL,
                    ContrasenaHash TEXT NOT NULL,
                    TipoUsuario TEXT NOT NULL,
                    Activo INTEGER NOT NULL DEFAULT 1,
                    DebeCambiarContrasena INTEGER NOT NULL DEFAULT 0
                );

                CREATE TABLE IF NOT EXISTS Clientes (
                    IdUsuario INTEGER PRIMARY KEY,
                    Peso REAL NOT NULL,
                    Estatura REAL NOT NULL,
                    FechaRegistro TEXT,
                    FOREIGN KEY (IdUsuario) REFERENCES Usuarios(Id)
                );

                CREATE TABLE IF NOT EXISTS Entrenadores (
                    IdUsuario INTEGER PRIMARY KEY,
                    ClaseImpartida TEXT DEFAULT 'Ninguna',
                    Turno TEXT,
                    FOREIGN KEY (IdUsuario) REFERENCES Usuarios(Id)
                );
            ";

            comando.ExecuteNonQuery();
        }
    }
}