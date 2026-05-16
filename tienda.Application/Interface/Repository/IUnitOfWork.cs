
using tienda.Application.Interface.Repository;
using tienda.Application.Interface.Service;

namespace Ecommerce.Application.Interface.Repository
{
    public interface IUnitOfWork
    {
        IVentaRepository Ventas { get; }
        IProductoRepository Productos { get; }

        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
        Task<int> SaveChangesAsync();
    }
}