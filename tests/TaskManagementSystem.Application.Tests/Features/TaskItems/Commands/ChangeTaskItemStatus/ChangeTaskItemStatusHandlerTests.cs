using System.Runtime.InteropServices;
using FluentAssertions;
using Moq;
using TaskManagementSystem.Application.Abstractions.Authentication;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Features.TaskItems.Commands.ChangeTaskItemStatus;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Tests.Features.TaskItems.Commands.ChangeTaskItemStatus;

public class ChangeTaskItemStatusHandlerTests
{
    private readonly Mock<ITaskItemReadRepository> _taskItemReadRepositoryMock
        = new();
    private readonly Mock<ITaskItemWriteRepository> _taskItemWriteRepositoryMock
        = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly ChangeTaskItemStatusCommandHandler _handler;

    public ChangeTaskItemStatusHandlerTests()
    {
        _handler = new ChangeTaskItemStatusCommandHandler(
            _taskItemReadRepositoryMock.Object,
            _taskItemWriteRepositoryMock.Object,
            _currentUserServiceMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTaskItemDoesNotExist()
    {
        var taskItemId = Guid.NewGuid();

        _taskItemReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId,
                true,
                It.IsAny<CancellationToken>()
            ))
            .ReturnsAsync((TaskItem?)null);

        var command = new ChangeTaskItemStatusCommand(
            taskItemId,
            TaskItemStatus.InProgress
        );

        await Assert.ThrowsAsync<NotFoundException>
            (() => _handler.Handle(
                command,
                CancellationToken.None));

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrowUnauthorizedException_WhenUserDoesNotExist()
    {
        var currentStatus = TaskItemStatus.Todo;
        var newStatus = TaskItemStatus.InProgress;
        var taskItemId = Guid.NewGuid();

        var taskItem = new TaskItem
        {
            Id = taskItemId,
            Title = "Test Task",
            Status = currentStatus
        };

        _taskItemReadRepositoryMock
            .Setup(t => t.GetByIdAsync(
                taskItemId,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(taskItem);

        _currentUserServiceMock
            .Setup(t => t.UserId)
            .Returns((Guid?)null);

        var command = new ChangeTaskItemStatusCommand(
            taskItemId,
            newStatus
        );

        await Assert.ThrowsAsync<UnauthorizedException>(
            () => _handler.Handle(
                command,
                CancellationToken.None));

        taskItem.Status.Should().Be(currentStatus);
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrowForbiddenException_WhenUserIsNotAdminAndTaskItemIsNotAssignedToCurrentUser()
    {
        var currentStatus = TaskItemStatus.Todo;
        var newStatus = TaskItemStatus.InProgress;
        var currentUserId = Guid.NewGuid();
        var assignedUserId = Guid.NewGuid();
        var taskItemId = Guid.NewGuid();

        var taskItem = new TaskItem
        {
            Id = taskItemId,
            Title = "Test Task",
            Status = currentStatus,
            UserId = assignedUserId
        };

        _taskItemReadRepositoryMock.
            Setup(t => t.GetByIdAsync(
                taskItemId,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(taskItem);

        _currentUserServiceMock
            .Setup(x => x.IsAdmin)
            .Returns(false);

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(currentUserId);

        var command = new ChangeTaskItemStatusCommand(
            taskItemId,
            newStatus);

        await Assert.ThrowsAsync<ForbiddenException>(
            () => _handler.Handle(
                command,
                CancellationToken.None));

        taskItem.Status.Should().Be(currentStatus);
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Theory]
    [InlineData(TaskItemStatus.Todo, TaskItemStatus.Todo)]
    [InlineData(TaskItemStatus.Todo, TaskItemStatus.Completed)]
    [InlineData(TaskItemStatus.InProgress, TaskItemStatus.InProgress)]
    [InlineData(TaskItemStatus.InProgress, TaskItemStatus.Todo)]
    [InlineData(TaskItemStatus.Completed, TaskItemStatus.Completed)]
    [InlineData(TaskItemStatus.Completed, TaskItemStatus.Todo)]
    public async Task Handle_ShouldThrowBusinessRuleException_WhenTransitionIsInvalid(
        TaskItemStatus currentStatus,
        TaskItemStatus newStatus)
    {
        var taskItemId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();

        var taskItem = new TaskItem
        {
            Id = taskItemId,
            Title = "Test Task",
            Status = currentStatus
        };

        _taskItemReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(taskItem);

        _currentUserServiceMock
            .Setup(x => x.IsAdmin)
            .Returns(true);

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(currentUserId);

        var command = new ChangeTaskItemStatusCommand(
            taskItemId,
            newStatus
        );

        await Assert.ThrowsAsync<BusinessRuleException>
            (() =>
                _handler.Handle(
                    command,
                    CancellationToken.None));

        taskItem.Status.Should().Be(currentStatus);
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Theory]
    [InlineData(TaskItemStatus.Todo, TaskItemStatus.InProgress)]
    [InlineData(TaskItemStatus.InProgress, TaskItemStatus.Completed)]
    [InlineData(TaskItemStatus.Completed, TaskItemStatus.InProgress)]
    public async Task Handle_ShouldChangeStatus_WhenStatusTransitionIsValid(
        TaskItemStatus currentStatus,
        TaskItemStatus newStatus)
    {
        var taskItemId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();

        var taskItem = new TaskItem
        {
            Id = taskItemId,
            Title = "Test Task",
            Status = currentStatus
        };

        _taskItemReadRepositoryMock.
            Setup(t => t.GetByIdAsync(
                taskItemId,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(taskItem);

        _currentUserServiceMock
            .Setup(x => x.IsAdmin)
            .Returns(true);

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(currentUserId);

        var command = new ChangeTaskItemStatusCommand(
            taskItemId,
            newStatus);

        await _handler.Handle(
            command,
            CancellationToken.None
        );

        taskItem.Status.Should().Be(newStatus);
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
