using MediatR;

namespace TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItemById;

public record GetTaskItemByIdQuery(Guid Id) : IRequest<TaskItemDetailDto>;