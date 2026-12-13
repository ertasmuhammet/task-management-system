using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Persistence.Context;

namespace TaskManagementSystem.Persistence.Repositories;

public class UserReadRepository : ReadRepository<User>, IUserReadRepository
{
    public UserReadRepository(AppDbContext context) : base(context)
    {
    }

    public Task<User?> GetByEmailWithRoleAsync(
        string email,
        bool tracking = false,
        CancellationToken cancellationToken = default)
    {
        var query = Table
            .Include(u => u.Role)
            .Where(u => u.Email == email);

        if (!tracking)
            query = query.AsNoTracking();

        return query.SingleOrDefaultAsync(cancellationToken);
    }
}