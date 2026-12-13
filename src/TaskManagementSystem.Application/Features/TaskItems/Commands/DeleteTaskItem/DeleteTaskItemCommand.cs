using MediatR;

namespace TaskManagementSystem.Application.Features.TaskItems.Commands.DeleteTaskItem;

public record DeleteTaskItemCommand(Guid Id) : IRequest<Unit>;