namespace TaskManagementSystem.Application.Features.Projects.Queries.GetProjectById;

public record ProjectDetailDto(
    Guid Id,
    string Name,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate,
    bool IsActive
);