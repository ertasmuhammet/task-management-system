using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Persistence.Context;

namespace TaskManagementSystem.Persistence.Repositories;

public class WriteRepository<TEntity> : RepositoryBase<TEntity>, IWriteRepository<TEntity> where TEntity : BaseEntity
{
    public WriteRepository(AppDbContext context) : base(context){}
    public async Task AddAsync(TEntity entity)
    {
        await Table.AddAsync(entity);
    }

    public async Task AddRangeAsync(IEnumerable<TEntity> entity)
    {
        await Table.AddRangeAsync(entity);
    }

    public void Remove(TEntity entity)
    {
        Table.Remove(entity);
    }

    public void RemoveRange(IEnumerable<TEntity> entity)
    {
        Table.RemoveRange(entity);
    }

    public void Update(TEntity entity)
    {
        Table.Update(entity);
    }

    public void UpdateRange(IEnumerable<TEntity> entity)
    {
        Table.UpdateRange(entity);
    }
}