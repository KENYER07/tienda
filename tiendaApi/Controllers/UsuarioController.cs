using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using tienda.Application.DTOs.Usuario;
using tienda.Application.Interface.Service;
using tienda.Application.Response;

namespace tienda.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuarioController(IUsuarioService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<
            RespuestaPaginada<UsuarioDto>>>
            ObtenerTodos(
                [FromQuery] int pagina = 1,
                [FromQuery] int tamanio = 10)
        {
            var registros = await _service
                .ObtenerTodosAsync(pagina, tamanio);

            var total = await _service
                .ContarAsync();

            var respuesta =
                new RespuestaPaginada<UsuarioDto>(
                    registros,
                    total,
                    pagina,
                    tamanio);

            return Ok(respuesta);
        }

        [HttpGet("{id}", Name = "ObtenerUsuario")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UsuarioDto>>
            ObtenerUsuario(string id)
        {
            var registro = await _service
                .ObtenerPorIdAsync(id);

            if (registro == null)
                return NotFound(
                    "Usuario no encontrado.");

            return Ok(registro);
        }
    }
}