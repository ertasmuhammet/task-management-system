using MediatR;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Features.TaskItems.Commands.CreateTaskItem;

public record CreateTaskItemCommand(
    string Title,
    string? Description,
    DateOnly? DueDate,
    TaskItemPriority Priority,
    Guid UserId,
    Guid ProjectId
) : IRequest<CreateTaskItemCommandResponse>;