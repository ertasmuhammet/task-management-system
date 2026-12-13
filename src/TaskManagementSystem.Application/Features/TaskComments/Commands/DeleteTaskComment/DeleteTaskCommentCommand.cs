using MediatR;

namespace TaskManagementSystem.Application.Features.TaskComments.Commands.DeleteTaskComment;

public record DeleteTaskCommentCommand(Guid Id) : IRequest<Unit>;