using Moq;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Models;
using TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItems;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;
using TaskManagementSystem.Domain.Enums;
using FluentAssertions;
using TaskManagementSystem.Application.Abstractions.Authentication;
using TaskManagementSystem.Application.Common.Exceptions;

namespace TaskManagementSystem.Application.Tests.Features.TaskItems.Queries.GetTaskItems;

public class GetTaskItemsQueryHandlerTests
{
    private readonly Mock<ITaskItemReadRepository> _taskItemReadRepositoryMock
        = new();

    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();

    private readonly GetTaskItemsQueryHandler _handler;

    public GetTaskItemsQueryHandlerTests()
    {
        _handler = new GetTaskItemsQueryHandler(
            _taskItemReadRepositoryMock.Object,
            _currentUserServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldUseRequestAssignedUserId_WhenUserIsAdmin()
    {
        var projectId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();
        var assignedUserId = Guid.NewGuid();

        var query = new GetTaskItemsQuery(
            PageNumber: 2,
            PageSize: 5,
            Search: "api",
            ProjectId: projectId,
            AssignedUserId: assignedUserId,
            Status: TaskItemStatus.InProgress,
            Priority: TaskItemPriority.High,
            SortBy: "Title",
            SortDirection: "asc"
        );

        var expectedResponse = new PagedResponse<TaskItemListDto>
        {
            Items =
            [
                new TaskItemListDto(
                Guid.NewGuid(),
                "API Task",
                "Test Description",
                DateOnly.FromDateTime(DateTime.UtcNow).AddDays(2),
                TaskItemPriority.High,
                TaskItemStatus.InProgress,
                assignedUserId,
                "Test User",
                projectId,
                "Test Project"
            )
            ],
            PageNumber = 2,
            PageSize = 5,
            TotalCount = 6
        };

        _taskItemReadRepositoryMock
            .Setup(x => x.GetPagedAsync(
                It.Is<TaskItemQueryParameters>(p =>
                    p.PageNumber == query.PageNumber &&
                    p.PageSize == query.PageSize &&
                    p.Search == query.Search &&
                    p.ProjectId == query.ProjectId &&
                    p.AssignedUserId == query.AssignedUserId &&
                    p.Status == query.Status &&
                    p.Priority == query.Priority &&
                    p.SortBy == query.SortBy &&
                    p.SortDirection == query.SortDirection),
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        _currentUserServiceMock
            .Setup(x => x.IsAdmin)
            .Returns(true);

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(currentUserId);

        var result = await _handler.Handle(
            query,
            CancellationToken.None);

        result.Should().BeSameAs(expectedResponse);

        _taskItemReadRepositoryMock.Verify(
           x => x.GetPagedAsync(
               It.Is<TaskItemQueryParameters>(p =>
                   p.AssignedUserId == assignedUserId),
               false,
               It.IsAny<CancellationToken>()),
           Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldUseCurrentUserId_WhenUserIsNotAdmin()
    {
        var projectId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();
        var assignedUserId = Guid.NewGuid();

        var query = new GetTaskItemsQuery(
            PageNumber: 2,
            PageSize: 5,
            Search: "api",
            ProjectId: projectId,
            AssignedUserId: assignedUserId,
            Status: TaskItemStatus.InProgress,
            Priority: TaskItemPriority.High,
            SortBy: "Title",
            SortDirection: "asc"
        );

        var expectedResponse = new PagedResponse<TaskItemListDto>
        {
            Items =
            [
                new TaskItemListDto(
                Guid.NewGuid(),
                "API Task",
                "Test Description",
                DateOnly.FromDateTime(DateTime.UtcNow).AddDays(2),
                TaskItemPriority.High,
                TaskItemStatus.InProgress,
                currentUserId,
                "Test User",
                projectId,
                "Test Project"
            )
            ],
            PageNumber = 2,
            PageSize = 5,
            TotalCount = 6
        };

        _taskItemReadRepositoryMock
            .Setup(x => x.GetPagedAsync(
                It.Is<TaskItemQueryParameters>(p =>
                    p.PageNumber == query.PageNumber &&
                    p.PageSize == query.PageSize &&
                    p.Search == query.Search &&
                    p.ProjectId == query.ProjectId &&
                    p.AssignedUserId == currentUserId &&
                    p.Status == query.Status &&
                    p.Priority == query.Priority &&
                    p.SortBy == query.SortBy &&
                    p.SortDirection == query.SortDirection),
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        _currentUserServiceMock
            .Setup(x => x.IsAdmin)
            .Returns(false);

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(currentUserId);

        var result = await _handler.Handle(
            query,
            CancellationToken.None);

        result.Should().BeSameAs(expectedResponse);

        _taskItemReadRepositoryMock.Verify(
           x => x.GetPagedAsync(
               It.Is<TaskItemQueryParameters>(p =>
                   p.AssignedUserId == currentUserId),
               false,
               It.IsAny<CancellationToken>()),
           Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowUnauthorizedException_WhenUserIsNotAdminAndCurrentUserIdIsNull()
    {
        var projectId = Guid.NewGuid();
        var assignedUserId = Guid.NewGuid();

        var query = new GetTaskItemsQuery(
            PageNumber: 2,
            PageSize: 5,
            Search: "api",
            ProjectId: projectId,
            AssignedUserId: assignedUserId,
            Status: TaskItemStatus.InProgress,
            Priority: TaskItemPriority.High,
            SortBy: "Title",
            SortDirection: "asc"
        );

        _currentUserServiceMock
            .Setup(x => x.IsAdmin)
            .Returns(false);

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns((Guid?)null);

        await Assert.ThrowsAsync<UnauthorizedException>(
            () => _handler.Handle(
                query,
                CancellationToken.None));

        _taskItemReadRepositoryMock.Verify(
            x => x.GetPagedAsync(
                It.IsAny<TaskItemQueryParameters>(),
                It.IsAny<bool>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldReturnPagedResponseWithCorrectParameters_WhenRequestIsValid()
    {
        var projectId = Guid.NewGuid();
        var assignedUserId = Guid.NewGuid();

        var query = new GetTaskItemsQuery(
            PageNumber: 2,
            PageSize: 5,
            Search: "api",
            ProjectId: projectId,
            AssignedUserId: assignedUserId,
            Status: TaskItemStatus.InProgress,
            Priority: TaskItemPriority.High,
            SortBy: "Title",
            SortDirection: "asc"
        );

        var expectedResponse = new PagedResponse<TaskItemListDto>
        {
            Items =
            [
                new TaskItemListDto(
                Guid.NewGuid(),
                "API Task",
                "Test Description",
                DateOnly.FromDateTime(DateTime.UtcNow).AddDays(2),
                TaskItemPriority.High,
                TaskItemStatus.InProgress,
                assignedUserId,
                "Test User",
                projectId,
                "Test Project"
            )
            ],
            PageNumber = 2,
            PageSize = 5,
            TotalCount = 6
        };

        _taskItemReadRepositoryMock
            .Setup(x => x.GetPagedAsync(
                It.Is<TaskItemQueryParameters>(p =>
                    p.PageNumber == query.PageNumber &&
                    p.PageSize == query.PageSize &&
                    p.Search == query.Search &&
                    p.ProjectId == query.ProjectId &&
                    p.AssignedUserId == query.AssignedUserId &&
                    p.Status == query.Status &&
                    p.Priority == query.Priority &&
                    p.SortBy == query.SortBy &&
                    p.SortDirection == query.SortDirection),
                false,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        _currentUserServiceMock
            .Setup(x => x.IsAdmin)
            .Returns(true);

        var result = await _handler.Handle(
            query,
            CancellationToken.None);

        result.Should().BeSameAs(expectedResponse);

        _taskItemReadRepositoryMock.Verify(
            x => x.GetPagedAsync(
                It.Is<TaskItemQueryParameters>(p =>
                    p.AssignedUserId == assignedUserId),
                false,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}