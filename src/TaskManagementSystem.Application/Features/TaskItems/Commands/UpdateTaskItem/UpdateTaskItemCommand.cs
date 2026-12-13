using MediatR;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Features.TaskItems.Commands.UpdateTaskItem;

public record UpdateTaskItemCommand(
    Guid Id,
    string Title,
    string? Description,
    DateOnly? DueDate,
    TaskItemPriority Priority,
    Guid UserId
) : IRequest<Unit>;