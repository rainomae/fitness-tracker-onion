namespace Base.Contracts;

public interface IBaseRepository<TEntity, TKey>
    where TEntity : class, IBaseEntity
    where TKey : struct, IEquatable<TKey>
{
    Task<IEnumerable<TEntity>> AllAsync(bool noTracking = true);
    Task<TEntity?> FindAsync(TKey id, bool noTracking = true);
    TEntity Add(TEntity entity);
    TEntity Update(TEntity entity);
    Task<TEntity?> RemoveAsync(TKey id);
    Task<bool> ExistsAsync(TKey id);
}
