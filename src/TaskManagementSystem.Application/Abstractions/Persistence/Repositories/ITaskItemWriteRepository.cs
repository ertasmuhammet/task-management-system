using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Abstractions.Persistence.Repositories;

public interface ITaskItemWriteRepository : IWriteRepository<TaskItem>
{
}