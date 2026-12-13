using TaskManagementSystem.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.API.Contracts.TaskItems;
using TaskManagementSystem.Application.Features.TaskItems.Commands.ChangeTaskItemStatus;
using TaskManagementSystem.Application.Features.TaskItems.Commands.CreateTaskItem;
using TaskManagementSystem.Application.Features.TaskItems.Commands.DeleteTaskItem;
using TaskManagementSystem.Application.Features.TaskItems.Commands.UpdateTaskItem;
using TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItemById;
using TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItems;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TaskItemsController : ControllerBase
{
    private readonly ISender _sender;
    public TaskItemsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> CreateTaskItem(
        [FromBody] CreateTaskItemCommand command, 
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            result
        );
    }

    [HttpGet]
    public async Task<IActionResult> GetTaskItems(
        [FromQuery] GetTaskItemsQuery query, 
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(query, cancellationToken);

        return StatusCode(
            StatusCodes.Status200OK,
            result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTaskItemById(
        [FromRoute] Guid id, 
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetTaskItemByIdQuery(id),cancellationToken);

        return StatusCode(
            StatusCodes.Status200OK,
            result
        );
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> UpdateTaskItem(
        [FromRoute] Guid id,
        [FromBody] UpdateTaskItemRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateTaskItemCommand(
            id,
            request.Title,
            request.Description,
            request.DueDate,
            request.Priority,
            request.UserId
        );

        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> DeleteTaskItem(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(
            new DeleteTaskItemCommand(id),
            cancellationToken);
        
        return NoContent();
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeTaskItemStatus(
        [FromRoute] Guid id,
        [FromBody] ChangeTaskItemStatusRequest request,
        CancellationToken cancellationToken)
    {
        await _sender.Send(
            new ChangeTaskItemStatusCommand(id,request.Status),
            cancellationToken);

        return NoContent();
    }
}