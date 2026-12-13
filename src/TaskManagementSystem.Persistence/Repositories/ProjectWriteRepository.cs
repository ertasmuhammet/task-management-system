using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Persistence.Context;

namespace TaskManagementSystem.Persistence.Repositories;

public class ProjectWriteRepository : WriteRepository<Project>, IProjectWriteRepository
{
    public ProjectWriteRepository(AppDbContext context) : base(context) {}
}