using tienda.Application.DTOs.Usuario;

namespace tienda.Application.Response
{
    public class RespuestaLoginDto
    {
        public UsuarioDto Usuario { get; set; } = null!;

        public string AccessToken { get; set; } = string.Empty;

        public DateTime ExpiraEn { get; set; }
    }
}