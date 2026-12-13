using TaskManagementSystem.Application.Common.Models;
using TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItems;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Abstractions.Persistence.Repositories;

public interface ITaskItemReadRepository : IReadRepository<TaskItem>
{
    Task<PagedResponse<TaskItemListDto>> GetPagedAsync(
        TaskItemQueryParameters queryParameters,
        bool tracking = false,
        CancellationToken cancellationToken = default);

    // Projenin silinmemiş görevlerini, silinmemiş yorumlarıyla birlikte (takip edilerek) getirir.
    Task<List<TaskItem>> GetByProjectIdWithCommentsAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);
}