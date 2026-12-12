using System.ComponentModel.DataAnnotations;

namespace G02_PrograAvanzadaWeb.Models
{
    public class RegistrarPlanificacionRequest
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Debe seleccionar una receta.")]
        public int IdReceta { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una fecha.")]
        public DateTime? Fecha { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un tipo de comida.")]
        public string TipoComida { get; set; } = string.Empty;
    }

    public class PlanificacionItem
    {
        public int IdPlanificacion { get; set; }

        public int IdUsuario { get; set; }

        public int IdReceta { get; set; }

        public string NombreReceta { get; set; } = string.Empty;

        public DateTime Fecha { get; set; }

        public string TipoComida { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; }
    }

    public class PlanificacionSemanalViewModel
    {
        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public List<PlanificacionItem> Planificaciones { get; set; }
            = new List<PlanificacionItem>();
    }

    public class ModificarPlanificacionRequest
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "La planificación no es válida.")]
        public int IdPlanificacion { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Debe seleccionar una receta.")]
        public int IdReceta { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una fecha.")]
        public DateTime? Fecha { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un tipo de comida.")]
        public string TipoComida { get; set; } = string.Empty;
    }
}