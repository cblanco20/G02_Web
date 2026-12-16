using System.ComponentModel.DataAnnotations;

namespace G02_PrograAvanzadaWeb.Models
{
    public class GenerarListaCompraRequest
    {
        [Required(ErrorMessage = "Debe indicar la fecha de inicio.")]
        public DateTime? FechaInicio { get; set; }

        [Required(ErrorMessage = "Debe indicar la fecha final.")]
        public DateTime? FechaFin { get; set; }

        [StringLength(150,
            ErrorMessage = "El nombre no puede superar 150 caracteres.")]
        public string? Nombre { get; set; }
    }
    public class GenerarListaCompraRespuesta
    {
        public int IdLista { get; set; }

        public string? Mensaje { get; set; }
    }

    public class ListaCompraResumen
    {
        public int IdLista { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public DateTime FechaCreacion { get; set; }

        public int TotalIngredientes { get; set; }

        public int Comprados { get; set; }
    }

    public class ListaCompraDetalleItem
    {
        public int IdDetalle { get; set; }

        public int IdIngrediente { get; set; }

        public string NombreIngrediente { get; set; } = string.Empty;

        public decimal Cantidad { get; set; }

        public string NombreUnidad { get; set; } = string.Empty;

        public string Abreviatura { get; set; } = string.Empty;

        public bool Comprado { get; set; }
    }

    public class ListaCompraDetalle
    {
        public int IdLista { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public DateTime FechaCreacion { get; set; }

        public List<ListaCompraDetalleItem> Items { get; set; } = new();
    }

    public class MarcarCompradoRequest
    {
        public bool Comprado { get; set; }
    }
}