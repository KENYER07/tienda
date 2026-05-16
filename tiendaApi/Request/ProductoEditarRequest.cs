using System.ComponentModel.DataAnnotations;

namespace tienda.Api.Request
{
    public class ProductoEditarRequest
    {
        [Required(ErrorMessage = "El nombre del producto es requerido.")]
        [MaxLength(40, ErrorMessage = "El nombre del producto no debe exceder los 40 caracteres.")]
        public string NombreProducto { get; set; } = null!;

        [Required(ErrorMessage = "La descripción del producto es requerida.")]
        [MaxLength(500, ErrorMessage = "La descripción no debe exceder los 500 caracteres.")]
        public string Descripcion { get; set; } = null!;

        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a cero.")]
        public decimal Precio { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "El código de barra es requerido.")]
        [MaxLength(40, ErrorMessage = "El código de barra no debe exceder 40 caracteres.")]
        public string CodigoBarra { get; set; } = null!;

        [Required(ErrorMessage = "El estado es requerido.")]
        [RegularExpression("Activo|Inactivo",
            ErrorMessage = "El estado solo puede ser Activo o Inactivo.")]
        public string Estado { get; set; } = "Activo";
    }
}
