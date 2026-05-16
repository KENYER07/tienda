using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using tienda.Api.Request;
using tienda.Application.DTOs.Producto;
using tienda.Application.Interface.Service;
using tienda.Application.Response;


namespace tienda.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoService _service;

        public ProductoController(IProductoService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Vendedor")]
        public async Task<ActionResult<RespuestaPaginada<ProductoDto>>> ObtenerTodos(
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanio = 10)
        {
            var productos = await _service.ObtenerProductosAsync(pagina, tamanio);
            var total = await _service.ContarAsync();

            var respuesta = new RespuestaPaginada<ProductoDto>(
                productos,
                total,
                pagina,
                tamanio);

            return Ok(respuesta);
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Admin,Vendedor")]
        public async Task<ActionResult<RespuestaPaginada<ProductoDto>>> Buscar(
            [FromQuery] string valor,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanio = 10)
        {
            var productos = await _service.BuscarProductosAsync(valor, pagina, tamanio);
            var total = await _service.ContarBusquedaAsync(valor);

            var respuesta = new RespuestaPaginada<ProductoDto>(
                productos,
                total,
                pagina,
                tamanio);

            return Ok(respuesta);
        }

        [HttpGet("{id:int}", Name = "ObtenerProducto")]
        public async Task<ActionResult<ProductoDto>> ObtenerPorId(int id)
        {
            var producto = await _service.ObtenerPorIdAsync(id);
            return Ok(producto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ProductoDto>> Crear([FromBody] ProductoCrearRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var dto = new ProductoCrearDto
            {
                NombreProducto = request.NombreProducto,
                Descripcion = request.Descripcion,
                Precio = request.Precio,
                Stock = request.Stock,
                CodigoBarra = request.CodigoBarra,
                Estado = request.Estado
            };

            var productoCreado = await _service.CrearAsync(dto);

            return CreatedAtRoute(
                "ObtenerProducto",
                new { id = productoCreado.ProductoId },
                productoCreado);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ProductoDto>> Editar(
            int id,
            [FromBody] ProductoEditarRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var dto = new ProductoEditarDto
            {
                NombreProducto = request.NombreProducto,
                Descripcion = request.Descripcion,
                Precio = request.Precio,
                Stock = request.Stock,
                CodigoBarra = request.CodigoBarra,
                Estado = request.Estado
            };

            var productoActualizado = await _service.ActualizarAsync(id, dto);

            return Ok(productoActualizado);
        }

        [HttpPatch("{id:int}/estado")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CambiarEstado(
            int id,
            [FromQuery] string estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
                return BadRequest("El estado es requerido.");

            if (estado != "Activo" && estado != "Inactivo")
                return BadRequest("Estado inválido. Solo se permite Activo o Inactivo.");

            await _service.CambiarEstadoAsync(id, estado);

            return NoContent();
        }
    }
}