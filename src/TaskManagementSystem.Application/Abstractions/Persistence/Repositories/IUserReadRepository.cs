using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Abstractions.Persistence.Repositories;

public interface IUserReadRepository : IReadRepository<User>
{
    Task<User?> GetByEmailWithRoleAsync(
        string email,
        bool tracking = false,
        CancellationToken cancellationToken = default);
}