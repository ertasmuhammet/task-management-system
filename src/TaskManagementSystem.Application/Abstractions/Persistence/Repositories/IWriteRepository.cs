namespace TaskManagementSystem.Application.Abstractions.Persistence.Repositories;

public interface IWriteRepository<TEntity> where TEntity : class
{
    Task AddAsync(TEntity entity);
    Task AddRangeAsync(IEnumerable<TEntity> entity);
    void Update(TEntity entity);
    void UpdateRange(IEnumerable<TEntity> entity);
    void Remove(TEntity entity);
    void RemoveRange(IEnumerable<TEntity> entity);
}