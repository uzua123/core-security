using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Infrastructure.Context;

namespace TsSecurity.Infrastructure.Repositories
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        protected readonly TsSecurityDbContext _context;
        protected readonly DbSet<TEntity> _dbSet;

        public Repository(TsSecurityDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }

        public async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            _dbSet.Attach(entity).State = EntityState.Detached;
            return entity;
        }
        public async Task<int> DeleteAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            _context.Remove(entity);
            return await _context.SaveChangesAsync(cancellationToken);
        }
        public async Task<TEntity?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
            => await _dbSet.FindAsync(id, cancellationToken) ?? null;
        public async Task<int> UpdatePartialAsync(TEntity entity, params Expression<Func<TEntity, object>>[] properties)
        {
            _dbSet.Attach(entity);
            foreach (var property in properties)
            {
                _context.Entry(entity).Property(property).IsModified = true;
            }

            return await _context.SaveChangesAsync();
        }
        public async Task<int> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            _dbSet.Attach(entity);
            _context.Update(entity);
            var result = await _context.SaveChangesAsync(cancellationToken);
            _dbSet.Attach(entity).State = EntityState.Detached;

            return result;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
            => await _dbSet.AsNoTracking().ToListAsync(cancellationToken);

        public async Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken = default)
            => await _dbSet.Where(expression).AsNoTracking().ToListAsync(cancellationToken);

        public async Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken = default)
            => await _dbSet.FirstOrDefaultAsync(expression, cancellationToken);

        public async Task<bool> ExistAsync(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AsNoTracking().AnyAsync(expression, cancellationToken);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(params string[] columnNames)
        {
            IQueryable<TEntity> query = _dbSet;
            foreach (var column in columnNames)
            {
                query = query.Include(column);
            }
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<TEntity>> FindByColumnNameAsync(string columnName, object value)
        {
            var parameter = Expression.Parameter(typeof(TEntity), "e");
            var property = Expression.Property(parameter, columnName);
            var constant = Expression.Constant(value);
            var equality = Expression.Equal(property, constant);
            var lambda = Expression.Lambda<Func<TEntity, bool>>(equality, parameter);
            return await _dbSet.Where(lambda).AsNoTracking().ToListAsync();
        }

        public async Task<int> AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddRangeAsync(entities, cancellationToken);
            var result = await _context.SaveChangesAsync(cancellationToken);
            foreach (var item in entities)
            {
                _dbSet.Attach(item).State = EntityState.Detached;
            }

            return result;
        }

        public async Task<int> UpdateRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
        {
            foreach (var entity in entities)
            {
                _dbSet.Attach(entity);
                _context.Entry(entity).State = EntityState.Modified;
            }

            var result = await _context.SaveChangesAsync(cancellationToken);

            foreach (var entity in entities)
            {
                _dbSet.Attach(entity).State = EntityState.Detached;
            }

            return result;
        }

        public async Task<int> DeleteRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
        {
            _dbSet.RemoveRange(entities);
            return await _context.SaveChangesAsync(cancellationToken);
        }








    }
}