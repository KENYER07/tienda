using Microsoft.EntityFrameworkCore;
using System.Drawing;
using tienda.Application.Interface.Repository;
using tienda.Domain.Entities;
using tienda.Infrastructure.Data;

namespace tienda.Infrastructure.Repositories
{
    public class VentaRepository : IVentaRepository
    {
        private readonly ApplicationDbContex _context;

        public VentaRepository(ApplicationDbContex context)
        {
            _context = context;
        }

        public async Task<Venta?> ObtenerPorIdAsync(int id)
        {
            return await _context.Ventas
                .AsNoTracking()
                .Include(v => v.Detalles)
                .FirstOrDefaultAsync(v => v.VentaId == id);
        }

        public async Task<IEnumerable<Venta>> ObtenerVentasAsync(int pagina, int tamano)
        {
            return await _context.Ventas
                .AsNoTracking()
                .Include(v => v.Detalles)
                .OrderByDescending(v => v.FechaVenta)
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync();
        }

        public async Task<IEnumerable<Venta>> ObtenerVentasPorUsuarioAsync(string usuarioId, int pagina, int tamano)
        {
            return await _context.Ventas
                .AsNoTracking()
                .Where(v => v.UsuarioId == usuarioId)
                .Include(v => v.Detalles)
                .OrderByDescending(v => v.FechaVenta)
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync();
        }

        public async Task<IEnumerable<Venta>> BuscarPorFechaAsync(DateOnly inicio, DateOnly fin)
        {
            return await _context.Ventas
                .AsNoTracking()
                .Where(v => v.FechaVenta >= inicio && v.FechaVenta <= fin)
                .Include(v => v.Detalles)
                .OrderByDescending(v => v.FechaVenta)
                .ToListAsync();
        }

        public async Task<int> ContarAsync()
        {
            return await _context.Ventas.CountAsync();
        }

        public async Task<int> ContarPorUsuarioAsync(string usuarioId)
        {
            return await _context.Ventas
                .Where(v => v.UsuarioId == usuarioId)
                .CountAsync();
        }

        public async Task<int> ContarBusquedaPorFechaAsync(DateOnly inicio, DateOnly fin)
        {
            return await _context.Ventas
                .Where(v => v.FechaVenta >= inicio && v.FechaVenta <= fin)
                .CountAsync();
        }

        public async Task CrearAsync(Venta venta)
        {
            await _context.Ventas.AddAsync(venta);
        }

        public Task CambiarEstadoAsync(Venta venta)
        {
            _context.Ventas.Update(venta);
            return Task.CompletedTask;
        }
    }
}