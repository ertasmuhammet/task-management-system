using FluentAssertions;
using Moq;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Features.Projects.Commands.DeleteProject;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Tests.Features.Projects.Commands.DeleteProject;

public class DeleteProjectCommandHandlerTests
{
    private readonly Mock<IProjectReadRepository> _projectReadRepositoryMock = new();
    private readonly Mock<IProjectWriteRepository> _projectWriteRepositoryMock = new();
    private readonly Mock<ITaskItemReadRepository> _taskItemReadRepositoryMock = new();
    private readonly Mock<ITaskItemWriteRepository> _taskItemWriteRepositoryMock = new();
    private readonly Mock<ITaskCommentWriteRepository> _taskCommentWriteRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();

    private readonly DeleteProjectCommandHandler _handler;

    public DeleteProjectCommandHandlerTests()
    {
        _handler = new DeleteProjectCommandHandler(
            _projectReadRepositoryMock.Object,
            _projectWriteRepositoryMock.Object,
            _taskItemReadRepositoryMock.Object,
            _taskItemWriteRepositoryMock.Object,
            _taskCommentWriteRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    private static TaskItem CreateTaskItem(Guid projectId, int commentCount)
    {
        var taskItem = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = $"Task {Guid.NewGuid()}",
            Priority = TaskItemPriority.Medium,
            Status = TaskItemStatus.Todo,
            UserId = Guid.NewGuid(),
            ProjectId = projectId
        };

        for (var i = 0; i < commentCount; i++)
        {
            taskItem.Comments.Add(new TaskComment
            {
                Id = Guid.NewGuid(),
                Content = $"Comment {i}",
                TaskItemId = taskItem.Id,
                UserId = Guid.NewGuid()
            });
        }

        return taskItem;
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenProjectDoesNotExist()
    {
        var projectId = Guid.NewGuid();

        _projectReadRepositoryMock
            .Setup(x => x.GetByIdAsync(projectId, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Project?)null);

        var act = () => _handler.Handle(
            new DeleteProjectCommand(projectId),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();

        _projectWriteRepositoryMock.Verify(x => x.Remove(It.IsAny<Project>()), Times.Never);
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldDeleteProjectWithTasksAndComments_InSingleSave()
    {
        var project = new Project { Id = Guid.NewGuid(), Name = "Project" };
        var taskItems = new List<TaskItem>
        {
            CreateTaskItem(project.Id, commentCount: 2),
            CreateTaskItem(project.Id, commentCount: 1)
        };

        _projectReadRepositoryMock
            .Setup(x => x.GetByIdAsync(project.Id, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        _taskItemReadRepositoryMock
            .Setup(x => x.GetByProjectIdWithCommentsAsync(project.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(taskItems);

        IEnumerable<TaskComment>? removedComments = null;
        _taskCommentWriteRepositoryMock
            .Setup(x => x.RemoveRange(It.IsAny<IEnumerable<TaskComment>>()))
            .Callback<IEnumerable<TaskComment>>(comments => removedComments = comments.ToList());

        await _handler.Handle(new DeleteProjectCommand(project.Id), CancellationToken.None);

        removedComments.Should().HaveCount(3);
        _taskItemWriteRepositoryMock.Verify(x => x.RemoveRange(taskItems), Times.Once);
        _projectWriteRepositoryMock.Verify(x => x.Remove(project), Times.Once);
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldDeleteProject_WhenProjectHasNoTasks()
    {
        var project = new Project { Id = Guid.NewGuid(), Name = "Empty Project" };

        _projectReadRepositoryMock
            .Setup(x => x.GetByIdAsync(project.Id, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        _taskItemReadRepositoryMock
            .Setup(x => x.GetByProjectIdWithCommentsAsync(project.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        await _handler.Handle(new DeleteProjectCommand(project.Id), CancellationToken.None);

        _projectWriteRepositoryMock.Verify(x => x.Remove(project), Times.Once);
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
