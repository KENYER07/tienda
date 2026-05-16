

namespace tienda.Application.DTOs.Producto
{
    public class ProductoEditarDto
    {
        public string NombreProducto { get; set; } = null!;
        public string Descripcion { get; set; } = null!;

        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string CodigoBarra { get; set; } = null!;
        public string Estado { get; set; }
    }
}
