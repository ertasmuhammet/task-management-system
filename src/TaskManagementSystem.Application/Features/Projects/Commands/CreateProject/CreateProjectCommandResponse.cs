namespace TaskManagementSystem.Application.Features.Projects.Commands.CreateProject;

public record CreateProjectCommandResponse(
    Guid Id,
    string Name,
    DateTime? CreatedAt
);