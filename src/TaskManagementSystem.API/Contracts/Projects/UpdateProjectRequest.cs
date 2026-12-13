namespace TaskManagementSystem.API.Contracts.Projects;

public record UpdateProjectRequest(
    string Name,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate,
    bool IsActive);