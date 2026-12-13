using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Persistence.Context;

namespace TaskManagementSystem.Persistence.Repositories;

public class TaskCommentWriteRepository : WriteRepository<TaskComment>, ITaskCommentWriteRepository
{
    public TaskCommentWriteRepository(AppDbContext context) : base(context) {}
}