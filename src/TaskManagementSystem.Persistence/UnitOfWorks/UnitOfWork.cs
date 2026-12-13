using Microsoft.EntityFrameworkCore;
using Npgsql;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Persistence.Context;

namespace TaskManagementSystem.Persistence.UnitOfWorks;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyConflictException(exception);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            } postgresException)
        {
            throw new DuplicateRecordException(
                postgresException.ConstraintName,
                exception);
        }
    }
}
