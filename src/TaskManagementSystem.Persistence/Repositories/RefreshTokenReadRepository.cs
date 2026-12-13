using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Persistence.Context;

namespace TaskManagementSystem.Persistence.Repositories;

public class RefreshTokenReadRepository
    : ReadRepository<RefreshToken>, IRefreshTokenReadRepository
{
    public RefreshTokenReadRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<RefreshToken?> GetByTokenHashWithUserAndRoleAsync(
        string tokenHash,
        bool tracking = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<RefreshToken> query = Table
            .Include(x => x.User)
            .ThenInclude(x => x.Role);

        if (!tracking)
        {
            query = query.AsNoTracking();
        }

        return await query.FirstOrDefaultAsync(
            x => x.TokenHash == tokenHash,
            cancellationToken);
    }
}
