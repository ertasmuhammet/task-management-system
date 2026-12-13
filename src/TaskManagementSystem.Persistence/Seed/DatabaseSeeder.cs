using Microsoft.Extensions.Configuration;
using TaskManagementSystem.Domain.Constants;
using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Application.Abstractions.Security;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Persistence.Context;

namespace TaskManagementSystem.Persistence.Seed;

public class DatabaseSeeder
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IConfiguration _configuration;

    public DatabaseSeeder(
        AppDbContext context,
        IPasswordHasher passwordHasher,
        IConfiguration configuration)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task SeedAsync(
    CancellationToken cancellationToken = default)
    {
        if (!await _context.Roles.AnyAsync(cancellationToken))
        {
            var adminRole = new Role
            {
                Id = Guid.NewGuid(),
                Name = RoleNames.Admin
            };

            var userRole = new Role
            {
                Id = Guid.NewGuid(),
                Name = RoleNames.User
            };

            await _context.Roles.AddRangeAsync(
                [adminRole, userRole],
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
        }

        if (!await _context.Users.AnyAsync(cancellationToken))
        {
            var adminPassword = _configuration["Seed:AdminPassword"];

            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(
                    "Seed:AdminPassword ayarı bulunamadı. " +
                    "user-secrets ile tanımlayın.");
            }

            var adminRole = await _context.Roles
                .FirstAsync(
                    role => role.Name == RoleNames.Admin,
                    cancellationToken);

            var adminUser = new User
            {
                Id = Guid.NewGuid(),
                UserName = "admin",
                Email = "admin@test.com",
                FirstName = "System",
                LastName = "Admin",
                PasswordHash = _passwordHasher.Hash(adminPassword),
                RoleId = adminRole.Id,
                IsActive = true
            };

            await _context.Users.AddAsync(
                adminUser,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
