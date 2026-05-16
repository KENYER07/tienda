using System.Text.Json.Serialization;

namespace tienda.Domain.Entities
{
    public class Venta
    {
        public int VentaId { get; set; }

        public string UsuarioId { get; set; } = null!;

        [JsonIgnore]
        public ApplicationUser? Usuario { get; set; }

        public decimal Total { get; set; }

        public string Estado { get; set; } = "Pendiente";

        public string MetodoPago { get; set; } = "Efectivo";

        public DateOnly FechaVenta { get; private set; }
            = DateOnly.FromDateTime(DateTime.Now);

        public ICollection<DetalleVenta> Detalles { get; set; }
            = new List<DetalleVenta>();
    }
}