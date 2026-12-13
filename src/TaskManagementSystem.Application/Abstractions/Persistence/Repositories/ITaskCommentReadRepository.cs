using System.Linq.Expressions;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Abstractions.Persistence.Repositories;

public interface ITaskCommentReadRepository : IReadRepository<TaskComment>
{
    Task<List<TaskComment>> GetCommentsListByTaskItemId(
        Guid taskItemId,
        bool tracking = false,
        CancellationToken cancellationToken = default);
}