using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Persistence.Context;

namespace TaskManagementSystem.Persistence.Repositories;

public class TaskCommentReadRepository : ReadRepository<TaskComment>, ITaskCommentReadRepository
{
    public TaskCommentReadRepository(AppDbContext context) : base(context) {}

    public async Task<List<TaskComment>> GetCommentsListByTaskItemId(
        Guid taskItemId, 
        bool tracking = false, 
        CancellationToken cancellationToken = default)
    {
        var query = Table.AsQueryable();

        if (!tracking)
        {
            query = query.AsNoTracking();
        }

        return await query
            .Where(x => x.TaskItemId == taskItemId)
            .Include(x => x.User)
            .ToListAsync(cancellationToken);
    }
}