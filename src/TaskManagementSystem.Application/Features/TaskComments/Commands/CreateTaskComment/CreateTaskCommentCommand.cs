using MediatR;

namespace TaskManagementSystem.Application.Features.TaskComments.Commands.CreateTaskComment;

public record CreateTaskCommentCommand(
    string Content,
    Guid TaskItemId
) : IRequest<CreateTaskCommentCommandResponse>;