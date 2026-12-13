using System.Linq.Expressions;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Abstractions.Persistence.Repositories;

public interface IReadRepository<TEntity> 
    where TEntity : BaseEntity
{
    IQueryable<TEntity> GetAll(bool tracking = false);
    IQueryable<TEntity> GetWhere(
        Expression<Func<TEntity, bool>> filter, 
        bool tracking = false);
    Task<TEntity?> GetByIdAsync(
        Guid id, 
        bool tracking = false, 
        CancellationToken cancellationToken = default);
    Task<TEntity?> GetSingleAsync(
        Expression<Func<TEntity, bool>> filter, 
        bool tracking = false, 
        CancellationToken cancellationToken = default);
    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> filter, 
        bool tracking = false, 
        CancellationToken cancellationToken = default);
}