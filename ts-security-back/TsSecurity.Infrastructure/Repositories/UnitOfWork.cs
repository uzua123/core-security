using Microsoft.EntityFrameworkCore;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Infrastructure.Context;

namespace TsSecurity.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TsSecurityDbContext _context;
        private readonly Dictionary<Type, object> _repositories = new();

        public UnitOfWork(TsSecurityDbContext context)
        {
            _context = context;
        }

        public IRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            if (_repositories.TryGetValue(typeof(TEntity), out var repository))
                return (IRepository<TEntity>)repository;

            var newRepo = new Repository<TEntity>(_context);
            _repositories[typeof(TEntity)] = newRepo;
            return newRepo;
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();

        public async Task<TEntity> ExecuteInTransactionAsync<TEntity>(Func<Task<TEntity>> action, CancellationToken cancellationToken = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                // Iniciamos la transacción
                await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    // Ejecutamos la acción pasada como parámetro
                    TEntity result = await action();

                    // Guardamos los cambios en la base de datos
                    await _context.SaveChangesAsync(cancellationToken);

                    // Confirmamos la transacción
                    await transaction.CommitAsync(cancellationToken);

                    return result;
                }
                catch(Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw new ApplicationException("Error al ejecutar la transacción. ", ex);
                }
            });
        }

        public void Dispose() => _context.Dispose();
    }
}