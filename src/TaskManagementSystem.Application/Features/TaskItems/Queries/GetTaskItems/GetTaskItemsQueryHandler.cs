using MediatR;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Models;
using TaskManagementSystem.Application.Abstractions.Authentication;
using TaskManagementSystem.Application.Common.Exceptions;

namespace TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItems;

public class GetTaskItemsQueryHandler
    : IRequestHandler<GetTaskItemsQuery, PagedResponse<TaskItemListDto>>
{
    private readonly ITaskItemReadRepository _taskItemReadRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetTaskItemsQueryHandler(
        ITaskItemReadRepository taskItemReadRepository,
        ICurrentUserService currentUserService)
    {
        _taskItemReadRepository = taskItemReadRepository;
        _currentUserService = currentUserService;
    }

    public async Task<PagedResponse<TaskItemListDto>> Handle(
        GetTaskItemsQuery request,
        CancellationToken cancellationToken)
    {
        var assignedUserId = _currentUserService.IsAdmin
            ? request.AssignedUserId
            : _currentUserService.UserId
                ?? throw new UnauthorizedException(
                    "Kullanıcı kimliği doğrulanamadı.");

        var queryParameters = new TaskItemQueryParameters(
            request.PageNumber,
            request.PageSize,
            request.Search,
            request.ProjectId,
            assignedUserId,
            request.Status,
            request.Priority,
            request.SortBy,
            request.SortDirection
        );

        return await _taskItemReadRepository.GetPagedAsync(
            queryParameters,
            false,
            cancellationToken
        );
    }
}