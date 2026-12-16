using System.ComponentModel.DataAnnotations;

namespace G02_API.Models
{
    public class DespensaItem
    {
        public int IdDespensa { get; set; }

        public int IdIngrediente { get; set; }

        public string NombreIngrediente { get; set; } = string.Empty;

        public decimal Cantidad { get; set; }

        public int IdUnidad { get; set; }

        public string NombreUnidad { get; set; } = string.Empty;

        public string Abreviatura { get; set; } = string.Empty;

        public DateTime FechaActualizacion { get; set; }
    }

    public class RegistrarDespensaRequest
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Debe seleccionar un ingrediente.")]
        public int IdIngrediente { get; set; }

        [Range(0.01, 99999999.99,
            ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public decimal Cantidad { get; set; }
    }

    public class ActualizarDespensaRequest
    {
        [Range(0.01, 99999999.99,
            ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public decimal Cantidad { get; set; }
    }
    public class RecetaDespensaResumen : RecetaResumen
    {
        public int IngredientesDisponibles { get; set; }

        public int PorcentajeCoincidencia { get; set; }

        public string Faltantes { get; set; } = string.Empty;
    }
}
