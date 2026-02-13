using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Infrastructure.Persistence;

namespace UrbanStep.Infrastructure.Repositories
{
    public class Repository<TEntity, TKey> : IRepository<TEntity, TKey>
        where TEntity : class
    {
        protected readonly AppDbContext _db;
        protected readonly DbSet<TEntity> _set;

        public Repository(AppDbContext db)
        {
            _db = db;
            _set = _db.Set<TEntity>();
        }

        public IQueryable<TEntity> Query(bool asNoTracking = true)
            => asNoTracking ? _set.AsNoTracking() : _set;

        public Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
            => _set.FindAsync(new object?[] { id }, ct).AsTask();

        public Task AddAsync(TEntity entity, CancellationToken ct = default)
            => _set.AddAsync(entity, ct).AsTask();

        public Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken ct = default)
        {
            _set.AddRange(entities);
            return Task.CompletedTask;
        }

        public void Update(TEntity entity) => _set.Update(entity);

        public void Remove(TEntity entity) => _set.Remove(entity);

        public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
            => _set.AnyAsync(predicate, ct);

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
            => _db.SaveChangesAsync(ct);

        public void RemoveRange(IEnumerable<TEntity> entities)
        {
            _db.RemoveRange(entities);
        }
    }
}
