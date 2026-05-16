using System.ComponentModel.DataAnnotations;

namespace tienda.Application.DTOs.Venta
{
    public class DetalleVentaCrearDto
    {
        [Required(ErrorMessage = "El producto es requerido.")]
        public int ProductoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public int Cantidad { get; set; }
    }
}