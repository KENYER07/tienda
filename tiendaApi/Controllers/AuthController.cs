using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using tienda.Application.DTOs.Usuario;
using tienda.Application.Interface.Service;
using tienda.Application.Response;

namespace tienda.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [HttpPost("registro")]
        public async Task<ActionResult<UsuarioDto>> Registro(
            [FromBody] UsuarioRegistroDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var usuarioCreado = await _service
                .RegistrarUsuarioAsync(dto);

            return Ok(usuarioCreado);
        }

        [HttpPost("login")]
        public async Task<ActionResult<RespuestaLoginDto>> Login(
            [FromBody] UsuarioLoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var respuesta = await _service
                .LoginAsync(dto);

            return Ok(respuesta);
        }
    }
}