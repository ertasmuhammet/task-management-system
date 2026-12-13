namespace TaskManagementSystem.Application.Features.Projects.Queries.GetProjects;

public record ProjectQueryParameters(
    Guid? UserId,
    string? Search,
    bool? IsActive,
    string? SortBy,
    string? SortDirection,
    int PageNumber,
    int PageSize);