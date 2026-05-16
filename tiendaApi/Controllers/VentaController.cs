using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using tienda.Application.DTOs.Venta;
using tienda.Application.Interface.Service;
using tienda.Application.Response;

namespace tienda.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentaController : ControllerBase
    {
        private readonly IVentaService _service;

        public VentaController(IVentaService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<VentaDto>>> ObtenerTodas(
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanio = 10)
        {
            var registros = await _service
                .ObtenerVentasAsync(pagina, tamanio);

            var total = await _service.ContarAsync();

            return Ok(
                new RespuestaPaginada<VentaDto>(
                    registros,
                    total,
                    pagina,
                    tamanio));
        }

        [HttpGet("buscar-por-fecha")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<VentaDto>>> BuscarPorFecha(
            [FromQuery] DateOnly inicio,
            [FromQuery] DateOnly fin)
        {
            var registros = await _service
                .BuscarPorFechaAsync(inicio, fin);

            var total = await _service
                .ContarBusquedaPorFechaAsync(inicio, fin);

            return Ok(
                new RespuestaPaginada<VentaDto>(
                    registros,
                    total,
                    1,
                    total));
        }

        [HttpGet("mis-ventas")]
        [Authorize(Roles = "Admin, Vendedor")]
        public async Task<ActionResult<IEnumerable<VentaDto>>> MisVentas(
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanio = 10)
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(usuarioId))
                return Unauthorized(
                    "Usuario no autenticado.");

            var registros = await _service
                .ObtenerVentasPorUsuarioAsync(
                    usuarioId,
                    pagina,
                    tamanio);

            var total = await _service
                .ContarPorUsuarioAsync(usuarioId);

            return Ok(
                new RespuestaPaginada<VentaDto>(
                    registros,
                    total,
                    pagina,
                    tamanio));
        }

        [HttpGet("{id:int}", Name = "ObtenerVenta")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<VentaDto>> ObtenerPorId(int id)
        {
            var registro = await _service
                .ObtenerPorIdAsync(id);

            if (registro == null)
                return NotFound(
                    "Venta no encontrada.");

            return Ok(registro);
        }

        [HttpPost]
         [Authorize(Roles = "Admin, Vendedor")]
        public async Task<ActionResult> Crear(
            [FromBody] VentaCrearDto dto)
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(usuarioId))
                return Unauthorized(
                    "Usuario no autenticado.");

            var venta = await _service
                .CrearAsync(dto, usuarioId);

            return CreatedAtRoute(
                "ObtenerVenta",
                new { id = venta.VentaId },
                venta);
        }

        [HttpPatch("{id:int}/estado")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CambiarEstado(
            int id,
            [FromQuery] string estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
                return BadRequest(
                    "El estado es requerido.");

            await _service
                .CambiarEstadoAsync(id, estado);

            return NoContent();
        }
    }
}