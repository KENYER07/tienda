using AutoMapper;
using tienda.Application.DTOs.Producto;
using tienda.Application.Interface.Repository;
using tienda.Application.Interface.Service;
using tienda.Domain.Entities;

namespace tienda.Application.Service
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repository;
        private readonly IMapper _mapper;

        public ProductoService(IProductoRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ProductoDto?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del producto debe ser mayor que cero.", nameof(id));

            var producto = await _repository.ObtenerPorIdAsync(id);

            if (producto == null)
                throw new KeyNotFoundException("Producto no encontrado.");

            return _mapper.Map<ProductoDto>(producto);
        }

        public async Task<IEnumerable<ProductoDto>> ObtenerProductosAsync(int pagina, int tamano)
        {
            var productos = await _repository.ObtenerProductosAsync(pagina, tamano);
            return _mapper.Map<IEnumerable<ProductoDto>>(productos);
        }

        public async Task<IEnumerable<ProductoDto>> BuscarProductosAsync(string valor, int pagina, int tamano)
        {
            var productos = await _repository.BuscarProductosAsync(valor, pagina, tamano);
            return _mapper.Map<IEnumerable<ProductoDto>>(productos);
        }

        public async Task<int> ContarAsync()
        {
            return await _repository.ContarAsync();
        }

        public async Task<int> ContarBusquedaAsync(string valor)
        {
            return await _repository.ContarBusquedaAsync(valor);
        }

        public async Task<ProductoDto> CrearAsync(ProductoCrearDto dto)
        {
            if (await _repository.ExisteNombreAsync(dto.NombreProducto))
                throw new InvalidOperationException("Ya existe un producto con ese nombre.");

            var producto = _mapper.Map<Producto>(dto);

            await _repository.CrearAsync(producto);

            return _mapper.Map<ProductoDto>(producto);
        }

        public async Task<ProductoDto> ActualizarAsync(int id, ProductoEditarDto dto)
        {
            var producto = await _repository.ObtenerPorIdAsync(id);

            if (producto == null)
                throw new KeyNotFoundException("Producto no encontrado.");

            if (await _repository.ExisteNombreAsync(dto.NombreProducto))
                throw new InvalidOperationException("Ya existe un producto con ese nombre.");

            _mapper.Map(dto, producto);

            await _repository.ActualizarAsync(producto);

            return _mapper.Map<ProductoDto>(producto);
        }

        public async Task CambiarEstadoAsync(int id, string estado)
        {
            if (id <= 0)
                throw new ArgumentException("El ID debe ser mayor que cero.");

            var producto = await _repository.ObtenerPorIdAsync(id);

            if (producto == null)
                throw new KeyNotFoundException("Producto no encontrado.");

            producto.Estado = estado;

            await _repository.CambiarEstadoAsync(producto);
        }
    }
}