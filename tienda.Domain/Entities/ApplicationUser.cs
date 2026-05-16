
using Microsoft.AspNetCore.Identity;

namespace tienda.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string NombreCompleto { get; set; } = null!;
        public string Rol { get; set; } = "Vendedor";
    }
}