using FitCR.Data;
using FitCR.Interfaces;
using FitCR.Models.Usuarios;
using Microsoft.Data.Sqlite;

namespace FitCR.Repositories
{
    /// <summary>
    /// Permite consultar y guardar usuarios en SQLite.
    /// </summary>
    public class RepositorioUsuariosSqlite : IRepositorioUsuarios
    {
        private readonly ConexionSqlite conexionSqlite;

        /// <summary>
        /// Inicializa el repositorio de usuarios.
        /// </summary>
        /// <param name="conexion">Conexión con SQLite.</param>
        public RepositorioUsuariosSqlite(ConexionSqlite conexion)
        {
            conexionSqlite = conexion;
        }

        /// <summary>
        /// Comprueba si existe un nombre de usuario.
        /// </summary>
        /// <param name="nombreUsuario">Nombre que se desea buscar.</param>
        /// <returns>True si el usuario existe.</returns>
        public bool ExisteNombreUsuario(string nombreUsuario)
        {
            using SqliteConnection conexion =
                conexionSqlite.CrearConexion();

            conexion.Open();

            string sql = @"SELECT COUNT(*) FROM Usuarios
                           WHERE NombreUsuario = @nombreUsuario";

            using SqliteCommand comando = conexion.CreateCommand();

            comando.CommandText = sql;

            comando.Parameters.AddWithValue(
                "@nombreUsuario", nombreUsuario);

            int cantidad = Convert.ToInt32(comando.ExecuteScalar());

            return cantidad > 0;
        }

        /// <summary>
        /// Registra un usuario y sus datos correspondientes.
        /// </summary>
        /// <param name="usuario">Usuario que se desea guardar.</param>
        public void Agregar(Usuario usuario)
        {
            using SqliteConnection conexion =
                conexionSqlite.CrearConexion();

            conexion.Open();

            using SqliteTransaction transaccion =
                conexion.BeginTransaction();

            using SqliteCommand comando = conexion.CreateCommand();

            comando.Transaction = transaccion;

            comando.CommandText = @"
                INSERT INTO Usuarios (
                    Nombre, NombreUsuario, Edad, ContrasenaHash,
                    TipoUsuario, Activo, DebeCambiarContrasena
                )
                VALUES (@nombre, @nombreUsuario, @edad, @contrasena,@tipo, @activo, @cambiarContrasena
                )
                RETURNING Id";

            comando.Parameters.AddWithValue("@nombre", usuario.Nombre);
            comando.Parameters.AddWithValue("@nombreUsuario", usuario.NombreUsuario);
            comando.Parameters.AddWithValue("@edad", usuario.Edad);
            comando.Parameters.AddWithValue("@contrasena", usuario.ContrasenaHash);
            comando.Parameters.AddWithValue("@tipo", usuario.ObtenerTipoUsuario());
            comando.Parameters.AddWithValue("@activo", usuario.Activo);
            comando.Parameters.AddWithValue("@cambiarContrasena", usuario.DebeCambiarContrasena);

            int id = Convert.ToInt32(comando.ExecuteScalar());

            comando.Parameters.Clear();

            if (usuario is Cliente cliente)
            {
                comando.CommandText = @"
                    INSERT INTO Clientes (
                        IdUsuario, Peso, Estatura, FechaRegistro
                    )
                    VALUES (@id, @peso, @estatura, @fecha)";

                comando.Parameters.AddWithValue("@id", id);
                comando.Parameters.AddWithValue("@peso", cliente.Peso);
                comando.Parameters.AddWithValue("@estatura", cliente.Estatura);

                if (cliente.FechaRegistro.HasValue)
                {
                    comando.Parameters.AddWithValue(
                        "@fecha", cliente.FechaRegistro.Value.ToString("O"));
                }
                else
                {
                    comando.Parameters.AddWithValue("@fecha", DBNull.Value);
                }

                comando.ExecuteNonQuery();
            }
            else if (usuario is Entrenador entrenador)
            {
                string turno = "";

                if (entrenador is EntrenadorGimnasio entrenadorGym)
                {
                    turno = entrenadorGym.Turno;
                }

                comando.CommandText = @"
                    INSERT INTO Entrenadores (
                        IdUsuario, ClaseImpartida, Turno
                    )
                    VALUES (@id, @clase, @turno)";

                comando.Parameters.AddWithValue("@id", id);
                comando.Parameters.AddWithValue("@clase", entrenador.ClaseImpartida);
                comando.Parameters.AddWithValue("@turno", turno);
                comando.ExecuteNonQuery();
            }

            transaccion.Commit();

            usuario.Id = id;
        }

        /// <summary>
        /// Busca un usuario almacenado en SQLite.
        /// </summary>
        /// <param name="nombreUsuario">Nombre del usuario que se desea buscar.</param>
        /// <returns>Usuario encontrado o null si no existe.</returns>
        public Usuario? BuscarPorNombreUsuario(string nombreUsuario)
        {
            using SqliteConnection baseDatos = conexionSqlite.CrearConexion();

            baseDatos.Open();

            using SqliteCommand comando = baseDatos.CreateCommand();

            comando.CommandText = @"
        SELECT u.Id, u.Nombre, u.NombreUsuario, u.Edad,
               u.ContrasenaHash, u.TipoUsuario, u.Activo,
               u.DebeCambiarContrasena,
               c.Peso, c.Estatura, c.FechaRegistro,
               e.ClaseImpartida, e.Turno
        FROM Usuarios u
        LEFT JOIN Clientes c ON u.Id = c.IdUsuario
        LEFT JOIN Entrenadores e ON u.Id = e.IdUsuario
        WHERE u.NombreUsuario = @nombreUsuario;
    ";

            comando.Parameters.AddWithValue(
                "@nombreUsuario", nombreUsuario);

            using SqliteDataReader lector = comando.ExecuteReader();

            if (!lector.Read())
            {
                return null;
            }

            Usuario usuario;
            string tipoUsuario = lector.GetString(5);

            switch (tipoUsuario)
            {
                case "Cliente":
                    Cliente cliente = new Cliente();

                    cliente.Peso = lector.GetDouble(8);
                    cliente.Estatura = lector.GetDouble(9);

                    if (!lector.IsDBNull(10))
                    {
                        cliente.FechaRegistro = DateTime.Parse(
                            lector.GetString(10),
                            System.Globalization.CultureInfo.InvariantCulture);
                    }

                    usuario = cliente;
                    break;

                case "Entrenador de Gimnasio":
                    EntrenadorGimnasio entrenador = new EntrenadorGimnasio();

                    entrenador.ClaseImpartida = lector.GetString(11);

                    if (!lector.IsDBNull(12))
                    {
                        entrenador.Turno = lector.GetString(12);
                    }

                    usuario = entrenador;
                    break;

                case "Entrenador Personal":
                    EntrenadorPersonal personal = new EntrenadorPersonal();

                    personal.ClaseImpartida = lector.GetString(11);

                    usuario = personal;
                    break;

                case "Administrador":
                    usuario = new Administrador();
                    break;

                default:
                    return null;
            }

            usuario.Id = lector.GetInt32(0);
            usuario.Nombre = lector.GetString(1);
            usuario.NombreUsuario = lector.GetString(2);
            usuario.Edad = lector.GetInt32(3);
            usuario.ContrasenaHash = lector.GetString(4);
            usuario.Activo = lector.GetBoolean(6);
            usuario.DebeCambiarContrasena = lector.GetBoolean(7);

            return usuario;
        }

    }
}
