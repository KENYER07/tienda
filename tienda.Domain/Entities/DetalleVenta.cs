using System.Text.Json.Serialization;

namespace tienda.Domain.Entities
{
    public class DetalleVenta
    {
        public int DetalleVentaId { get; set; }

        public int VentaId { get; set; }

        [JsonIgnore]
        public Venta? Venta { get; set; }

        public int ProductoId { get; set; }

        [JsonIgnore]
        public Producto? Producto { get; set; }

        public string NombreProducto { get; set; } = null!;

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal { get; set; }
    }
}