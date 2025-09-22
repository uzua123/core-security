namespace TsSecurity.Application.Interfaces.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<TEntity> Repository<TEntity>() where TEntity : class;

        Task<TEntity> ExecuteInTransactionAsync<TEntity>(Func<Task<TEntity>> action, CancellationToken cancellationToken = default);

    }
}
