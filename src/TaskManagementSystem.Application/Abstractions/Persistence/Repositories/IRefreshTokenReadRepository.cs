using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Abstractions.Persistence.Repositories;

public interface IRefreshTokenReadRepository
    : IReadRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenHashWithUserAndRoleAsync(
        string tokenHash,
        bool tracking = false,
        CancellationToken cancellationToken = default);

}
