
namespace tienda.Domain.Entities
{
    public class Producto
    {
        public int ProductoId {  get; set; }
        public string NombreProducto { get; set; } = null!;
        public string Descripcion { get; set; } = null!;

        public decimal Precio { get; set; }
        public int Stock {  get; set; }
        public string CodigoBarra { get; set; } = null!;
        public string Estado { get; set; } = "Disponible";
        public DateTime FechaRegistro { get; private set; } = DateTime.Now;
        public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();


    }
}
