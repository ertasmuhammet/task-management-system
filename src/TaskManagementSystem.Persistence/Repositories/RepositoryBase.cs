using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Persistence.Context;

namespace TaskManagementSystem.Persistence.Repositories;

public abstract class RepositoryBase<TEntity> 
    where TEntity : BaseEntity
{
    protected readonly AppDbContext _context;
    public RepositoryBase(AppDbContext context)
    {
        _context = context;
    }
    protected DbSet<TEntity> Table
    {
        get
        {
            return _context.Set<TEntity>();
        }
    } 
}