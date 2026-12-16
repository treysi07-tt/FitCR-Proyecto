namespace FitCR.Models.Usuarios
{
    public class EntrenadorGimnasio : Entrenador
    {
        public string Turno { get; set; } = "";
        public override string ObtenerTipoUsuario()
        {
            return "Entrenador de Gimnasio";
        }
    }
}