using MediatR;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Features.TaskItems.Commands.ChangeTaskItemStatus;

public record ChangeTaskItemStatusCommand(
    Guid Id,
    TaskItemStatus Status
) : IRequest<Unit>;