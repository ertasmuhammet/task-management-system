using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.API.Contracts.TaskItems;

public record ChangeTaskItemStatusRequest(TaskItemStatus Status);