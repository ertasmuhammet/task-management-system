using FluentAssertions;
using Moq;
using TaskManagementSystem.Application.Abstractions.Authentication;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItemById;
using TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItems;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Tests.Features.TaskItems.Queries.GetTaskItemById;

public class GetTaskItemByIdQueryHandlerTests
{
    private readonly Mock<ITaskItemReadRepository> _taskItemReadRepositoryMock
        = new();
    private readonly Mock<ICurrentUserService> _currentServiceMock = new();
    private readonly GetTaskItemByIdHandler _handler;

    public GetTaskItemByIdQueryHandlerTests()
    {
        _handler = new GetTaskItemByIdHandler(
            _taskItemReadRepositoryMock.Object,
            _currentServiceMock.Object
        );
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTaskItemDoesNotExist()
    {
        var taskItemId = Guid.NewGuid();

        _taskItemReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem?)null);

        var query = new GetTaskItemByIdQuery(taskItemId);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.Handle(
                query,
                CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ShouldReturnTaskItemDetailDto_WhenUserIsAdmin()
    {
        var taskItemId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();
        var assignedUserId = Guid.NewGuid();

        var taskItem = new TaskItem
        {
            Id = taskItemId,
            Title = "Valid Title",
            Description = null,
            DueDate = null,
            Priority = TaskItemPriority.High,
            Status = TaskItemStatus.Todo,
            UserId = assignedUserId,
            ProjectId = Guid.NewGuid()
        };

        _taskItemReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(taskItem);

        _currentServiceMock
            .Setup(x => x.IsAdmin)
            .Returns(true);

        _currentServiceMock
            .Setup(x => x.UserId)
            .Returns(currentUserId);

        var query = new GetTaskItemByIdQuery(taskItemId);

        var result = await _handler.Handle(
            query,
            CancellationToken.None);

        result.Should().BeEquivalentTo(
            taskItem,
            options => options.ExcludingMissingMembers());
    }

    [Fact]
    public async Task Handle_ShouldReturnTaskItemDetailDto_WhenTaskItemIsAssignedToCurrentUser()
    {
        var taskItemId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();

        var taskItem = new TaskItem
        {
            Id = taskItemId,
            Title = "Valid Title",
            Description = null,
            DueDate = null,
            Priority = TaskItemPriority.High,
            Status = TaskItemStatus.Todo,
            UserId = currentUserId,
            ProjectId = Guid.NewGuid()
        };

        _taskItemReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(taskItem);

        _currentServiceMock
            .Setup(x => x.IsAdmin)
            .Returns(false);

        _currentServiceMock
            .Setup(x => x.UserId)
            .Returns(currentUserId);

        var query = new GetTaskItemByIdQuery(taskItemId);

        var result = await _handler.Handle(
            query,
            CancellationToken.None);

        result.Should().BeEquivalentTo(
            taskItem,
            options => options.ExcludingMissingMembers());
    }

    [Fact]
    public async Task Handle_ShouldThrowForbiddenException_WhenUserIsNotAdminAndTaskItemIsNotAssignedToCurrentUser()
    {
        var taskItemId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();
        var assignedUserId = Guid.NewGuid();

        var taskItem = new TaskItem
        {
            Id = taskItemId,
            Title = "Valid Title",
            Description = null,
            DueDate = null,
            Priority = TaskItemPriority.High,
            Status = TaskItemStatus.Todo,
            UserId = assignedUserId,
            ProjectId = Guid.NewGuid()
        };

        _taskItemReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(taskItem);

        _currentServiceMock
            .Setup(x => x.IsAdmin)
            .Returns(false);

        _currentServiceMock
            .Setup(x => x.UserId)
            .Returns(currentUserId);

        var query = new GetTaskItemByIdQuery(taskItemId);

        await Assert.ThrowsAsync<ForbiddenException>(
            () => _handler.Handle(
                query,
                CancellationToken.None));
    }
}
