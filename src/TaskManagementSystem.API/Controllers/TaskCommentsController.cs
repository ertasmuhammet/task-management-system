using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Application.Features.TaskComments.Commands.CreateTaskComment;
using TaskManagementSystem.Application.Features.TaskComments.Commands.DeleteTaskComment;
using TaskManagementSystem.Application.Features.TaskComments.Queries.GetTaskCommentsByTaskItemId;

namespace TaskManagementSystem.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TaskCommentsController : ControllerBase
{
    private readonly ISender _sender;

    public TaskCommentsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTaskComment(
        [FromBody] CreateTaskCommentCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteTaskComment(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(
            new DeleteTaskCommentCommand(id),
            cancellationToken);

        return NoContent();
    }

    // GET /api/taskcomments?taskItemId={taskItemId}
    [HttpGet]
    public async Task<IActionResult> GetTaskCommentsByTaskItemId(
        [FromQuery] Guid taskItemId,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetTaskCommentsByTaskItemIdQuery(taskItemId),
            cancellationToken);
        
        return StatusCode(
            StatusCodes.Status200OK,
            result);
    }
}