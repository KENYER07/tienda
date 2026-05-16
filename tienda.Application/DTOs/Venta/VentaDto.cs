

namespace tienda.Application.DTOs.Venta
{
    public class VentaDto
    {
        public int VentaId { get; set; }

        public string UsuarioId { get; set; } = null!;

        public decimal Total { get; set; }

        public string Estado { get; set; } = "Pendiente";
        public string MetodoPago { get; set; } = "Efectivo";

        public DateOnly FechaVenta { get; set; }

        public List<DetalleVentaDto> Detalles { get; set; } = new();

    }
}