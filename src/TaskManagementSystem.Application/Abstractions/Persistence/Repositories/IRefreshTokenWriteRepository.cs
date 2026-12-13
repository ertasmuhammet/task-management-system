using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Abstractions.Persistence.Repositories;

public interface IRefreshTokenWriteRepository
    : IWriteRepository<RefreshToken>
{
    // Kullanıcının tüm aktif token'larını tek bir UPDATE sorgusuyla hemen iptal eder.
    // SaveChanges beklemez; eşzamanlılık kontrolüne takılmaz.
    Task<int> RevokeAllActiveByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
