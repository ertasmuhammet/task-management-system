using System.Linq.Expressions;
using Moq;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Features.TaskItems.Commands.CreateTaskItem;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Tests.Features.TaskItems.Commands.CreateTaskItem;

public class CreateTaskItemCommandHandlerTests
{
    private readonly Mock<IProjectReadRepository> _projectReadRepositoryMock
        = new();
    private readonly Mock<IUserReadRepository> _userReadRepositoryMock = new();
    private readonly Mock<ITaskItemReadRepository> _taskItemReadRepositoryMock
        = new();
    private readonly Mock<ITaskItemWriteRepository> _taskItemWriteRepositoryMock
        = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly CreateTaskItemCommandHandler _handler;

    public CreateTaskItemCommandHandlerTests()
    {
        _handler = new CreateTaskItemCommandHandler(
            _projectReadRepositoryMock.Object,
            _userReadRepositoryMock.Object,
            _taskItemReadRepositoryMock.Object,
            _taskItemWriteRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    private static CreateTaskItemCommand CreateCommand(
        string? title = "Valid Title",
        string? description = null,
        DateOnly? dueDate = null,
        TaskItemPriority priority = TaskItemPriority.Low,
        Guid? userId = null,
        Guid? projectId = null)
    {
        return new CreateTaskItemCommand(
            title,
            description,
            dueDate,
            priority,
            userId ?? Guid.NewGuid(),
            projectId ?? Guid.NewGuid());
    }

    private static Project CreateProject(
        Guid? id = null,
        string name = "Valid Name",
        string? description = null,
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        bool isActive = true)
    {
        return new Project
        {
            Id = id ?? Guid.NewGuid(),
            Name = name,
            Description = description,
            StartDate = startDate,
            EndDate = endDate,
            IsActive = isActive
        };
    }

    private static User CreateUser(
        Guid? userId = null,
        bool isActive = true)
    {
        return new User
        {
            Id = userId ?? Guid.NewGuid(),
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
    public async Task Handle_ShouldThrowNotFoundException_WhenProjectDoesNotExist()
    {
        var projectId = Guid.NewGuid();

        _projectReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                projectId,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Project?)null);

        var command = CreateCommand(projectId: projectId);

        await Assert.ThrowsAsync<NotFoundException>
            (() => _handler.Handle(
                command,
                CancellationToken.None));

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);

    }

    [Fact]
    public async Task Handle_ShouldThrowBusinessRuleException_WhenProjectIsNotActive()
    {
        var project = CreateProject(isActive: false);

        _projectReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                project.Id,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        var command = CreateCommand(projectId: project.Id);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _handler.Handle(
                command,
                CancellationToken.None));
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenUserDoesNotExist()
    {
        var project = CreateProject();

        _projectReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                project.Id,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        var userId = Guid.NewGuid();

        _userReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                userId,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var command = CreateCommand(projectId: project.Id, userId: userId);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.Handle(
                command,
                CancellationToken.None));

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrowBusinessRuleException_WhenUserIsNotActive()
    {
        var project = CreateProject();

        _projectReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                project.Id,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        var user = CreateUser(isActive: false);

        _userReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                user.Id,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var command = CreateCommand(projectId: project.Id, userId: user.Id);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _handler.Handle(
                command,
                CancellationToken.None));

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrowAlreadyExistException_WhenTitleAlreadyExist()
    {
        var project = CreateProject();

        _projectReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                project.Id,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        var user = CreateUser();

        _userReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                user.Id,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _taskItemReadRepositoryMock
            .Setup(x => x.AnyAsync(
                It.IsAny<Expression<Func<TaskItem, bool>>>(),
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var command = CreateCommand(projectId: project.Id, userId: user.Id);

        await Assert.ThrowsAsync<AlreadyExistsException>(
            () => _handler.Handle(
                command,
                CancellationToken.None));

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldCreateTaskItem_WhenRequestIsValid()
    {
        var project = CreateProject();

        _projectReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                project.Id,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        var user = CreateUser();

        _userReadRepositoryMock
            .Setup(x => x.GetByIdAsync(
                user.Id,
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _taskItemReadRepositoryMock
            .Setup(x => x.AnyAsync(
                It.IsAny<Expression<Func<TaskItem, bool>>>(),
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var command = CreateCommand(
            projectId: project.Id,
            userId: user.Id);

        await _handler.Handle(
            command,
            CancellationToken.None);

        _taskItemWriteRepositoryMock.Verify(
            x => x.AddAsync(
                It.Is<TaskItem>(taskItem =>
                    taskItem.Title == command.Title &&
                    taskItem.Description == command.Description &&
                    taskItem.DueDate == command.DueDate &&
                    taskItem.Priority == command.Priority &&
                    taskItem.Status == TaskItemStatus.Todo &&
                    taskItem.ProjectId == command.ProjectId &&
                    taskItem.UserId == command.UserId)),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}