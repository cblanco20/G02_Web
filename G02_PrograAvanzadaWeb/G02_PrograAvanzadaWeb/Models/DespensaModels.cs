namespace G02_PrograAvanzadaWeb.Models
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

    public class DespensaViewModel
    {
        public List<DespensaItem> Items { get; set; } = new();

        public List<IngredienteItem> IngredientesDisponibles { get; set; } = new();
    }

    public class RegistrarDespensaRequest
    {
        public int IdIngrediente { get; set; }

        public decimal Cantidad { get; set; }
    }

    public class ActualizarDespensaRequest
    {
        public decimal Cantidad { get; set; }
    }
    public class RecetaDespensaResumen : RecetaResumen
    {
        public int IngredientesDisponibles { get; set; }

        public int PorcentajeCoincidencia { get; set; }

        public string Faltantes { get; set; } = string.Empty;
    }

    public class RecetasDespensaViewModel
    {
        public List<RecetaDespensaResumen> Recetas { get; set; } = new();

        public bool SoloCompletas { get; set; }
    }
}
