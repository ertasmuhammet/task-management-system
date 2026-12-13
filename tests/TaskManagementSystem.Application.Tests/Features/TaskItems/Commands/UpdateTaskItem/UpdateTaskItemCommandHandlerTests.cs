using System.Linq.Expressions;
using FluentAssertions;
using Moq;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Features.TaskItems.Commands.UpdateTaskItem;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Tests.Features.TaskItems.Commands.UpdateTaskItem;

public class UpdateTaskItemCommandHandlerTests
{
    private readonly Mock<ITaskItemReadRepository> _taskItemReadRepositoryMock = new();
    private readonly Mock<IUserReadRepository> _userReadRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly UpdateTaskItemCommandHandler _handler;

    public UpdateTaskItemCommandHandlerTests()
    {
        _handler = new UpdateTaskItemCommandHandler(
            _taskItemReadRepositoryMock.Object,
            _userReadRepositoryMock.Object,
            _unitOfWorkMock.Object
        );
    }

    private static UpdateTaskItemCommand CreateCommand(
        Guid taskItemId,
        Guid userId,
        string title = "Task Title",
        string? description = null,
        DateOnly? dueDate = null,
        TaskItemPriority priority = TaskItemPriority.Low)
    {
        return new UpdateTaskItemCommand(
            taskItemId,
            title,
            description,
            dueDate,
            priority,
            userId
        );
    }

    private static TaskItem CreateTaskItem(
        Guid taskItemId,
        Guid userId,
        string title = "Task Title")
    {
        return new TaskItem
        {
            Id = taskItemId,
            Title = title,
            Description = null,
            DueDate = null,
            Priority = TaskItemPriority.Low,
            Status = TaskItemStatus.Todo,
            UserId = userId,
            ProjectId = Guid.NewGuid()
        };
    }

    private static User CreateUser(
        Guid userId,
        bool isActive
    )
    {
        return new User 
        {
            Id = userId,
            UserName = "testuser",
            PasswordHash = "test-hash",
            FirstName = "Test",
            LastName = "User",
            Email = "test@example.com",
            RoleId = Guid.NewGuid(),
            IsActive = isActive
        };
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTaskItemDoesNotExist()
    {
        var taskItemId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        _taskItemReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem?)null);

        var command = CreateCommand(taskItemId,userId);

        await Assert.ThrowsAsync<NotFoundException>
            (() => _handler.Handle(
                command,
                CancellationToken.None));

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Fact]
    public async Task Handle_ShouldThrowAlreadyExistsException_WhenTitleAlreadyExists()
    {
        var taskItemId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var oldTitle = "old title";

        var taskItem = CreateTaskItem(taskItemId,userId,oldTitle);

        _taskItemReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(taskItem);

        _taskItemReadRepositoryMock
            .Setup(x => x.AnyAsync(
                It.IsAny<Expression<Func<TaskItem,bool>>>(),
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var command = CreateCommand(taskItemId, userId, "new title");

        await Assert.ThrowsAsync<AlreadyExistsException>
            (() => _handler.Handle(
                command,
                CancellationToken.None));
            
        taskItem.Title.Should().Be(oldTitle);
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenUserDoesNotExist()
    {
        var taskItemId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var taskItem = CreateTaskItem(taskItemId,userId);

        _taskItemReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(taskItem);
        
        _taskItemReadRepositoryMock
            .Setup(x => x.AnyAsync(
                It.IsAny<Expression<Func<TaskItem,bool>>>(),
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _userReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                userId,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var command = CreateCommand(taskItemId,userId);

        await Assert.ThrowsAsync<NotFoundException>
            (() => _handler.Handle(
                command,
                CancellationToken.None)
        );

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);

    }

    [Fact]
    public async Task Handle_ShouldThrowBusinessRuleException_WhenUserIsInActive()
    {
        var taskItemId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var taskItem = CreateTaskItem(taskItemId, userId);

        var user = CreateUser(userId,false);

        _taskItemReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(taskItem);
        
        _taskItemReadRepositoryMock
            .Setup(x => x.AnyAsync(
                It.IsAny<Expression<Func<TaskItem, bool>>>(),
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _userReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                userId,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var command = CreateCommand(taskItemId,userId);

        await Assert.ThrowsAsync<BusinessRuleException>
            (() => _handler.Handle(
                    command,
                    CancellationToken.None));

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldUpdateTaskItem_WhenRequestIsValid()
    {
        var taskItemId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var taskItem = CreateTaskItem(taskItemId, userId);

        var user = CreateUser(userId,true);

        _taskItemReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId,
                true,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(taskItem);
        
        _taskItemReadRepositoryMock
            .Setup(x => x.AnyAsync(
                It.IsAny<Expression<Func<TaskItem, bool>>>(),
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _userReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                userId,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var command = CreateCommand(
            taskItemId,
            userId,
            "Updated Title",
            "Updated Description",
            DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5),
            TaskItemPriority.High);

        await _handler.Handle(
            command,
            CancellationToken.None);

        taskItem.Title.Should().Be(command.Title);
        taskItem.Description.Should().Be(command.Description);
        taskItem.DueDate.Should().Be(command.DueDate);
        taskItem.Priority.Should().Be(command.Priority);
        taskItem.UserId.Should().Be(command.UserId);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}