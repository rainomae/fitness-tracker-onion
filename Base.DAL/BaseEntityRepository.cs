using Base.Contracts;
using Base.Domain;
using Microsoft.EntityFrameworkCore;

namespace Base.DAL;

public class BaseEntityRepository<TEntity, TKey, TDbContext>
    : IBaseRepository<TEntity, TKey>
    where TEntity : BaseEntity
    where TKey : struct, IEquatable<TKey>
    where TDbContext : DbContext
{
    protected readonly TDbContext DbContext;
    protected DbSet<TEntity> DbSet => DbContext.Set<TEntity>();

    public BaseEntityRepository(TDbContext dbContext)
    {
        DbContext = dbContext;
    }

    protected virtual IQueryable<TEntity> GetQuery(bool noTracking = true)
    {
        var query = DbSet.AsQueryable();
        if (noTracking)
        {
            query = query.AsNoTracking();
        }
        return query;
    }

    public virtual async Task<IEnumerable<TEntity>> AllAsync(bool noTracking = true)
    {
        return await GetQuery(noTracking)
            .Where(e => EF.Property<DateTime?>(e, "DeleteTime") == null)
            .ToListAsync();
    }

    public virtual async Task<TEntity?> FindAsync(TKey id, bool noTracking = true)
    {
        return await GetQuery(noTracking)
            .Where(e => EF.Property<DateTime?>(e, "DeleteTime") == null)
            .FirstOrDefaultAsync(e => e.Id == (Guid)(object)id);
    }

    public virtual TEntity Add(TEntity entity)
    {
        return DbSet.Add(entity).Entity;
    }

    public virtual TEntity Update(TEntity entity)
    {
        return DbSet.Update(entity).Entity;
    }

    public virtual async Task<TEntity?> RemoveAsync(TKey id)
    {
        var entity = await DbSet
            .FirstOrDefaultAsync(e => e.Id == (Guid)(object)id);
        if (entity == null) return null;

        // Soft delete
        DbContext.Entry(entity).Property("DeleteTime").CurrentValue = DateTime.UtcNow;
        DbSet.Update(entity);
        return entity;
    }

    public virtual async Task<bool> ExistsAsync(TKey id)
    {
        return await GetQuery()
            .Where(e => EF.Property<DateTime?>(e, "DeleteTime") == null)
            .AnyAsync(e => e.Id == (Guid)(object)id);
    }
}
