using FluentAssertions;
using Moq;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Features.TaskItems.Commands.CreateTaskItem;
using TaskManagementSystem.Application.Features.TaskItems.Commands.DeleteTaskItem;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Tests.Features.TaskItems.Commands.DeleteTaskItem;

public class DeleteTaskItemCommandHandlerTests
{
    private readonly Mock<ITaskItemReadRepository> _taskItemReadRepositoryMock 
        = new();
    private readonly Mock<ITaskItemWriteRepository> _taskItemWriteRepositoryMock 
        = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();

    private readonly DeleteTaskItemCommandHandler _handler;

    public DeleteTaskItemCommandHandlerTests()
    {
        _handler = new DeleteTaskItemCommandHandler(
            _taskItemReadRepositoryMock.Object,
            _taskItemWriteRepositoryMock.Object,
            _unitOfWorkMock.Object
        );
    }

    [Fact]
    public async Task Handle_ShouldHaveError_WhenTaskItemDoesNotExist()
    {
        var taskItemId = Guid.NewGuid();

        _taskItemReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem?)null);

        var command = new DeleteTaskItemCommand(taskItemId);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.Handle(
                command,
                CancellationToken.None));
        
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldDeleteTaskItem_WhenRequestIsValid()
    {
        var taskItem = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Valid Title",
            Description = null,
            DueDate = null,
            Priority = TaskItemPriority.High,
            Status = TaskItemStatus.Todo,
            UserId = Guid.NewGuid(),
            ProjectId = Guid.NewGuid()
        };

        _taskItemReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItem.Id,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(taskItem);
        
        var command = new DeleteTaskItemCommand(taskItem.Id);
        
        await _handler.Handle(command,CancellationToken.None);

        _taskItemWriteRepositoryMock.Verify(
            x => x.Remove(taskItem),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}