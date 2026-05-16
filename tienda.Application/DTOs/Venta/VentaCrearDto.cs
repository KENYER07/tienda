using System.ComponentModel.DataAnnotations;

namespace tienda.Application.DTOs.Venta
{
    public class VentaCrearDto
    {
        [Required(ErrorMessage = "El método de pago es requerido.")]
        public string MetodoPago { get; set; } = "Efectivo";

        [Required(ErrorMessage = "Debe incluir al menos un producto.")]
        public List<DetalleVentaCrearDto> Detalles { get; set; } = new();
    }
}