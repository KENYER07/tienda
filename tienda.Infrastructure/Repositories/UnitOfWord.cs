using Ecommerce.Application.Interface.Repository;
using Microsoft.EntityFrameworkCore.Storage;
using tienda.Application.Interface.Repository;
using tienda.Infrastructure.Data;

namespace tienda.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContex _context;
        private IDbContextTransaction? _transaction;

        public IVentaRepository Ventas { get; }
        public IProductoRepository Productos { get; }

        public UnitOfWork(
            ApplicationDbContex context,
            IVentaRepository ventaRepository,
            IProductoRepository productoRepository)
        {
            _context = context;
            Ventas = ventaRepository;
            Productos = productoRepository;
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
            await _transaction!.CommitAsync();
        }

        public async Task RollbackAsync()
        {
            if (_transaction != null)
                await _transaction.RollbackAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}