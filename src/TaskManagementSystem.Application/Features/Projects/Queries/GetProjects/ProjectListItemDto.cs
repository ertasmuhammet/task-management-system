namespace TaskManagementSystem.Application.Features.Projects.Queries.GetProjects;

public record ProjectListItemDto(
    Guid Id,
    string Name,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate,
    bool IsActive);