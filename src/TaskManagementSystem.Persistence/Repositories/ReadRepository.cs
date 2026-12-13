using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Persistence.Context;

namespace TaskManagementSystem.Persistence.Repositories;

public class ReadRepository<TEntity> 
    : RepositoryBase<TEntity>, IReadRepository<TEntity> 
    where TEntity : BaseEntity
{
    public ReadRepository(AppDbContext context) : base(context) { }
    public IQueryable<TEntity> GetAll(bool tracking)
    {
        var query = Table.AsQueryable();
        if (!tracking)
        {
            query = query.AsNoTracking();
        }
        return query;
    }

    public IQueryable<TEntity> GetWhere(
        Expression<Func<TEntity, bool>> filter, 
        bool tracking)
    {
        var query = Table.AsQueryable();
        if (!tracking)
        {
            query = query.AsNoTracking();
        }
        return query.Where(filter);
    }

    public async Task<TEntity?> GetByIdAsync(
        Guid id, 
        bool tracking, 
        CancellationToken cancellationToken = default)
    {
        var query = Table.AsQueryable();
        if (!tracking)
        {
            query = query.AsNoTracking();
        }
        return await query.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
    }

    public async Task<TEntity?> GetSingleAsync(
        Expression<Func<TEntity, bool>> filter, 
        bool tracking = false, 
        CancellationToken cancellationToken = default)
    {
        var query = Table.AsQueryable();
        if (!tracking)
        {
            query = query.AsNoTracking();
        }
        return await query.SingleOrDefaultAsync(filter, cancellationToken);
    }

    public async Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> filter, 
        bool tracking = false, 
        CancellationToken cancellationToken = default)
    {
        var query = Table.AsQueryable();
        if (!tracking)
        {
            query = query.AsNoTracking();
        }
        return await query.AnyAsync(filter, cancellationToken);
    }
}