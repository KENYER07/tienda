using tienda.Application.DTOs.Usuario;

namespace tienda.Application.Interface.Service
{
    public interface IUsuarioService
    {
        Task<UsuarioDto?> ObtenerPorIdAsync(string id);

        Task<IEnumerable<UsuarioDto>>
            ObtenerTodosAsync(int pagina, int tamano);

        Task<int> ContarAsync();
    }
}