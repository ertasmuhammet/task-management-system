using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using TaskManagementSystem.Application.Abstractions.Authentication;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Persistence.Interceptors;

public class AuditableEntityInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserService _currentUserService;

    public AuditableEntityInterceptor(
        ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ApplyAuditInformation(eventData.Context);

        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation(eventData.Context);

        return base.SavingChangesAsync(
            eventData,
            result,
            cancellationToken);
    }

    private void ApplyAuditInformation(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var currentUserId = _currentUserService.UserId;
        var utcNow = DateTime.UtcNow;

        var entries = context.ChangeTracker
            .Entries<AuditableEntity>();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    ApplyCreatedAudit(
                        entry.Entity,
                        currentUserId,
                        utcNow);

                    break;

                case EntityState.Modified:
                    ApplyUpdatedAudit(
                        entry,
                        currentUserId,
                        utcNow);

                    break;

                case EntityState.Deleted:
                    ApplyDeletedAudit(
                        entry,
                        currentUserId,
                        utcNow);

                    break;
            }
        }
    }

    private static void ApplyCreatedAudit(
        AuditableEntity entity,
        Guid? currentUserId,
        DateTime utcNow)
    {
        entity.CreatedAt = utcNow;
        entity.CreatedBy = currentUserId;

        entity.UpdatedAt = null;
        entity.UpdatedBy = null;

        entity.IsDeleted = false;
        entity.DeletedAt = null;
        entity.DeletedBy = null;
    }

    private static void ApplyUpdatedAudit(
        Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<AuditableEntity> entry,
        Guid? currentUserId,
        DateTime utcNow)
    {
        entry.Entity.UpdatedAt = utcNow;
        entry.Entity.UpdatedBy = currentUserId;

        entry.Property(entity => entity.CreatedAt)
            .IsModified = false;

        entry.Property(entity => entity.CreatedBy)
            .IsModified = false;
    }

    private static void ApplyDeletedAudit(
        Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<AuditableEntity> entry,
        Guid? currentUserId,
        DateTime utcNow)
    {
        entry.State = EntityState.Modified;

        entry.Entity.IsDeleted = true;
        entry.Entity.DeletedAt = utcNow;
        entry.Entity.DeletedBy = currentUserId;

        entry.Entity.UpdatedAt = utcNow;
        entry.Entity.UpdatedBy = currentUserId;

        entry.Property(entity => entity.CreatedAt)
            .IsModified = false;

        entry.Property(entity => entity.CreatedBy)
            .IsModified = false;
    }
}