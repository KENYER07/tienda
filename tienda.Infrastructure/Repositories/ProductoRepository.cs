using Microsoft.EntityFrameworkCore;
using tienda.Application.Interface.Repository;
using tienda.Domain.Entities;
using tienda.Infrastructure.Data;

namespace tienda.Infrastructure.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly ApplicationDbContex _context;

        public ProductoRepository(ApplicationDbContex context)
        {
            _context = context;
        }

        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Productos
                .FirstOrDefaultAsync(
                    p => p.ProductoId == id);
        }

        public async Task<IEnumerable<Producto>>
            ObtenerProductosAsync(
                int pagina,
                int tamano)
        {
            return await _context.Productos
                .AsNoTracking()
                .Where(p => p.Estado == "Activo")
                .OrderBy(p => p.NombreProducto)
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync();
        }

        public async Task<IEnumerable<Producto>>
            BuscarProductosAsync(
                string valor,
                int pagina,
                int tamano)
        {
            var query = _context.Productos
                .AsNoTracking()
                .Where(p => p.Estado == "Activo")
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda =
                    valor.Trim().ToLower();

                query = query.Where(p =>
                    p.NombreProducto
                        .ToLower()
                        .Contains(busqueda)

                    ||

                    p.Descripcion
                        .ToLower()
                        .Contains(busqueda)

                    ||

                    p.CodigoBarra
                        .ToLower()
                        .Contains(busqueda));
            }

            return await query
                .OrderBy(p => p.NombreProducto)
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync();
        }

        public async Task<int> ContarAsync()
        {
            return await _context.Productos
                .CountAsync(
                    p => p.Estado == "Activo");
        }

        public async Task<int>
            ContarBusquedaAsync(string valor)
        {
            var query = _context.Productos
                .AsNoTracking()
                .Where(p => p.Estado == "Activo");

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda =
                    valor.Trim().ToLower();

                query = query.Where(p =>
                    p.NombreProducto
                        .ToLower()
                        .Contains(busqueda)

                    ||

                    p.Descripcion
                        .ToLower()
                        .Contains(busqueda)

                    ||

                    p.CodigoBarra
                        .ToLower()
                        .Contains(busqueda));
            }

            return await query.CountAsync();
        }

        public async Task<bool>
            ExisteNombreAsync(
                string nombreProducto)
        {
            var nombreNormalizado =
                nombreProducto
                    .Trim()
                    .ToLower();

            return await _context.Productos
                .AnyAsync(p =>
                    p.NombreProducto
                        .ToLower() ==
                    nombreNormalizado);
        }

        public async Task CrearAsync(
            Producto producto)
        {
            await _context.Productos
                .AddAsync(producto);

            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(
            Producto producto)
        {
            _context.Entry(producto).State =
                EntityState.Modified;

            await _context.SaveChangesAsync();
        }

        public Task MarcarComoModificadoAsync(
            Producto producto)
        {
            _context.Entry(producto).State =
                EntityState.Modified;

            return Task.CompletedTask;
        }

        public async Task CambiarEstadoAsync(
            Producto producto)
        {
            _context.Entry(producto).State =
                EntityState.Modified;

            await _context.SaveChangesAsync();
        }
    }
}