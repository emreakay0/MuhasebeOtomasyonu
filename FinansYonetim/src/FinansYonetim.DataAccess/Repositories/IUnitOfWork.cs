using FinansYonetim.Core.Entities;
using FinansYonetim.DataAccess.Context;

namespace FinansYonetim.DataAccess.Repositories;

public interface IUnitOfWork : IAsyncDisposable, IDisposable
{
    FinansDbContext Context { get; }
    IGenericRepository<T> Repository<T>() where T : BaseEntity;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
