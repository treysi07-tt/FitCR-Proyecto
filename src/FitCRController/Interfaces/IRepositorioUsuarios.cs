using FitCR.Models.Usuarios;

namespace FitCR.Interfaces
{
    /// <summary>
    /// Define las operaciones para almacenar y consultar usuarios.
    /// </summary>
    public interface IRepositorioUsuarios
    {
        /// <summary>
        /// Verifica si un nombre de usuario ya existe.
        /// </summary>
        /// <param name="nombreUsuario">Nombre que se desea consultar.</param>
        /// <returns>Verdadero si el usuario existe.</returns>
        bool ExisteNombreUsuario(string nombreUsuario);

        /// <summary>
        /// Agrega un usuario a la base de datos.
        /// </summary>
        /// <param name="usuario">Usuario que se desea registrar.</param>
        void Agregar(Usuario usuario);

        /// <summary>
        /// Busca un usuario por su nombre de usuario.
        /// </summary>
        /// <param name="nombreUsuario">Nombre del usuario que se busca.</param>
        /// <returns>Usuario encontrado o null si no existe.</returns>
        Usuario? BuscarPorNombreUsuario(string nombreUsuario);
    }
}
