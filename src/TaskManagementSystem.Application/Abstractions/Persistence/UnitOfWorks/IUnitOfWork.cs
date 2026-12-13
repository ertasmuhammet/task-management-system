namespace TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}