namespace G02_PrograAvanzadaWeb.Models
{
    public class ErrorConsulta
    {
        public int IdError { get; set; }

        public int? IdUsuario { get; set; }

        public string? NombreUsuario { get; set; }

        public string Mensaje { get; set; } = string.Empty;

        public string Origen { get; set; } = string.Empty;

        public DateTime FechaError { get; set; }
    }
}