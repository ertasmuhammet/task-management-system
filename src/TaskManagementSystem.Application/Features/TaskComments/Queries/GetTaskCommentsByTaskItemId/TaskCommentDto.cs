namespace TaskManagementSystem.Application.Features.TaskComments.Queries.GetTaskCommentsByTaskItemId;

public record TaskCommentDto(
    Guid Id,
    string Content,
    Guid UserId,
    string UserName
);