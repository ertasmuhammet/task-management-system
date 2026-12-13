using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Persistence.Context;

namespace TaskManagementSystem.Persistence.Repositories;

public class RefreshTokenWriteRepository
    : WriteRepository<RefreshToken>, IRefreshTokenWriteRepository
{
    public RefreshTokenWriteRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<int> RevokeAllActiveByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await Table
            .Where(x => x.UserId == userId && !x.IsRevoked)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(x => x.IsRevoked, true),
                cancellationToken);
    }
}
