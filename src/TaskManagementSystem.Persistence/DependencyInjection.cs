using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;
using TaskManagementSystem.Persistence.Context;
using TaskManagementSystem.Persistence.Interceptors;
using TaskManagementSystem.Persistence.Repositories;
using TaskManagementSystem.Persistence.Seed;
using TaskManagementSystem.Persistence.UnitOfWorks;

namespace TaskManagementSystem.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<AppDbContext>(
            (serviceProvider, options) =>
            {
                var auditableEntityInterceptor =
                    serviceProvider.GetRequiredService<
                        AuditableEntityInterceptor>();

                options.UseNpgsql(
                    configuration.GetConnectionString(
                        "DefaultConnection"));

                options.AddInterceptors(
                    auditableEntityInterceptor);
            });

        services.AddScoped<IUserReadRepository, UserReadRepository>();
        services.AddScoped<IUserWriteRepository, UserWriteRepository>();
        services.AddScoped<IProjectWriteRepository, ProjectWriteRepository>();
        services.AddScoped<IProjectReadRepository, ProjectReadRepository>();
        services.AddScoped<ITaskItemReadRepository, TaskItemReadRepository>();
        services.AddScoped<ITaskItemWriteRepository, TaskItemWriteRepository>();
        services.AddScoped<ITaskCommentReadRepository, TaskCommentReadRepository>();
        services.AddScoped<ITaskCommentWriteRepository, TaskCommentWriteRepository>();
        services.AddScoped<IRefreshTokenReadRepository, RefreshTokenReadRepository>();
        services.AddScoped<IRefreshTokenWriteRepository, RefreshTokenWriteRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<DatabaseSeeder>();

        services.AddScoped(typeof(IReadRepository<>), typeof(ReadRepository<>));
        services.AddScoped(typeof(IWriteRepository<>), typeof(WriteRepository<>));

        return services;
    }
}