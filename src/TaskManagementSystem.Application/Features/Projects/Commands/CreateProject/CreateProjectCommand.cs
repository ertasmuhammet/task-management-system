using MediatR;

namespace TaskManagementSystem.Application.Features.Projects.Commands.CreateProject;

public record CreateProjectCommand(
    string Name,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate
) : IRequest<CreateProjectCommandResponse>;