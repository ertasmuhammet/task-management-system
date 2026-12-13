using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Persistence.Context;

namespace TaskManagementSystem.Persistence.Repositories;

public class TaskItemWriteRepository : WriteRepository<TaskItem>, ITaskItemWriteRepository
{
    public TaskItemWriteRepository(AppDbContext context) : base(context)
    {
    }
}