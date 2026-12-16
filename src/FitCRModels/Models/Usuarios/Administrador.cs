namespace FitCR.Models.Usuarios
{
    public class Administrador : Usuario
    {
        public override string ObtenerTipoUsuario()
        {
            return "Administrador";
        }
    }
}
