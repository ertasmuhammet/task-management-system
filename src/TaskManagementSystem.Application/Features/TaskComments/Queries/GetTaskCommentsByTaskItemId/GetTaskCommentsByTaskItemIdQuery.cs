using MediatR;

namespace TaskManagementSystem.Application.Features.TaskComments.Queries.GetTaskCommentsByTaskItemId;

public record GetTaskCommentsByTaskItemIdQuery(
    Guid TaskItemId
) : IRequest<List<TaskCommentDto>>;