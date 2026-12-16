using Microsoft.Data.Sqlite;

namespace FitCR.Data
{
    /// <summary>
    /// Permite crear conexiones con la base de datos SQLite.
    /// </summary>
    public class ConexionSqlite
    {
        private readonly string rutaBaseDatos;

        /// <summary>
        /// Inicializa la conexión con la ruta de la base de datos.
        /// </summary>
        /// <param name="rutaRecibida">
        /// Ruta donde se encuentra la base de datos.
        /// </param>
        public ConexionSqlite(string rutaRecibida)
        {
            rutaBaseDatos = rutaRecibida;
        }

        /// <summary>
        /// Crea una conexión con la base de datos SQLite.
        /// </summary>
        /// <returns>Conexión a la base de datos.</returns>
        public SqliteConnection CrearConexion()
        {
            SqliteConnectionStringBuilder cadena = new();

            cadena.DataSource = rutaBaseDatos;
            cadena.ForeignKeys = true;

            return new SqliteConnection(cadena.ToString());
        }
    }
}