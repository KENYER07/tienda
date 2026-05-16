using AutoMapper;
using Ecommerce.Application.Interface.Repository;
using Microsoft.AspNetCore.Identity;
using tienda.Application.DTOs.Venta;
using tienda.Application.Interface.Repository;
using tienda.Application.Interface.Service;
using tienda.Domain.Entities;

namespace tienda.Application.Service
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _repository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public VentaService(
            IVentaRepository repository,
            UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _repository = repository;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<VentaDto>> BuscarPorFechaAsync(
            DateOnly inicio,
            DateOnly fin)
        {
            if (inicio > fin)
                throw new ArgumentException(
                    "La fecha inicial no puede ser mayor a la final.");

            var registros = await _repository
                .BuscarPorFechaAsync(inicio, fin);

            return _mapper.Map<IEnumerable<VentaDto>>(registros);
        }

        public async Task<IEnumerable<VentaDto>> ObtenerVentasPorUsuarioAsync(
            string usuarioId,
            int pagina,
            int tamano)
        {
            if (string.IsNullOrWhiteSpace(usuarioId))
                throw new ArgumentException(
                    "El usuario es requerido.");

            var registros = await _repository
                .ObtenerVentasPorUsuarioAsync(
                    usuarioId,
                    pagina,
                    tamano);

            return _mapper.Map<IEnumerable<VentaDto>>(registros);
        }

        public async Task CambiarEstadoAsync(int id, string estado)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El ID de la venta debe ser mayor que cero.");

            var venta = await _repository.ObtenerPorIdAsync(id);

            if (venta == null)
                throw new KeyNotFoundException(
                    "Venta no encontrada.");

            venta.Estado = estado;

            await _repository.CambiarEstadoAsync(venta);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> ContarAsync()
        {
            return await _repository.ContarAsync();
        }

        public async Task<int> ContarPorUsuarioAsync(string usuarioId)
        {
            return await _repository
                .ContarPorUsuarioAsync(usuarioId);
        }

        public async Task<int> ContarBusquedaPorFechaAsync(
            DateOnly inicio,
            DateOnly fin)
        {
            return await _repository
                .ContarBusquedaPorFechaAsync(inicio, fin);
        }

        public async Task<Venta> CrearAsync(
            VentaCrearDto dto,
            string usuarioId)
        {
            if (dto == null)
                throw new ArgumentNullException(
                    nameof(dto),
                    "La venta no puede ser nula.");

            if (dto.Detalles == null || !dto.Detalles.Any())
                throw new ArgumentException(
                    "La venta debe tener al menos un detalle.");

            var usuario = await _userManager
                .FindByIdAsync(usuarioId);

            if (usuario == null)
                throw new KeyNotFoundException(
                    "Usuario no encontrado.");

            if (dto.Detalles
                .GroupBy(d => d.ProductoId)
                .Any(g => g.Count() > 1))
            {
                throw new ArgumentException(
                    "No se permiten productos repetidos.");
            }

            var venta = new Venta
            {
                UsuarioId = usuarioId,
                Estado = "Pendiente",
                MetodoPago = dto.MetodoPago,
                Detalles = new List<DetalleVenta>()
            };

            foreach (var d in dto.Detalles)
            {
                var producto = await _unitOfWork
                    .Productos
                    .ObtenerPorIdAsync(d.ProductoId);

                if (producto == null)
                    throw new KeyNotFoundException(
                        $"Producto con ID {d.ProductoId} no existe.");

                if (producto.Stock < d.Cantidad)
                    throw new InvalidOperationException(
                        $"Stock insuficiente para {producto.NombreProducto}");

                var detalle = new DetalleVenta
                {
                    ProductoId = producto.ProductoId,
                    NombreProducto = producto.NombreProducto,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = d.Cantidad * producto.Precio
                };

                venta.Detalles.Add(detalle);

                // Descontar stock
                producto.Stock -= d.Cantidad;

                await _unitOfWork
                    .Productos
                    .MarcarComoModificadoAsync(producto);
            }

            // Calcular total
            venta.Total = venta.Detalles.Sum(d => d.Subtotal);

            await _unitOfWork.Ventas.CrearAsync(venta);

            await _unitOfWork.SaveChangesAsync();

            return venta;
        }

        public async Task<IEnumerable<VentaDto>> ObtenerVentasAsync(
            int pagina,
            int tamano)
        {
            var registros = await _repository
                .ObtenerVentasAsync(pagina, tamano);

            return _mapper.Map<IEnumerable<VentaDto>>(registros);
        }

        public async Task<VentaDto?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El ID de la venta debe ser mayor que cero.");

            var venta = await _repository
                .ObtenerPorIdAsync(id);

            return _mapper.Map<VentaDto?>(venta);
        }
    }
}