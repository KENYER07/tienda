using tienda.Application.DTOs.Usuario;
using tienda.Application.Response;

namespace tienda.Application.Interface.Service
{
    public interface IAuthService
    {
        Task<RespuestaLoginDto>
            LoginAsync(UsuarioLoginDto dto);

        Task<UsuarioDto>
            RegistrarUsuarioAsync(UsuarioRegistroDto dto);
    }
}