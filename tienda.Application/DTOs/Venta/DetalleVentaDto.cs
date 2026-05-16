namespace tienda.Application.DTOs.Venta
{
    public class DetalleVentaDto
    {
        public int DetalleVentaId { get; set; }

        public int VentaId { get; set; }

        public int ProductoId { get; set; }

        public string NombreProducto { get; set; } = null!;

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal { get; set; }
    }
}