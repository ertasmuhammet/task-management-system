using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.API.Contracts.Projects;
using TaskManagementSystem.Application.Features.Projects.Commands.CreateProject;
using TaskManagementSystem.Application.Features.Projects.Commands.DeleteProject;
using TaskManagementSystem.Application.Features.Projects.Commands.UpdateProject;
using TaskManagementSystem.Application.Features.Projects.Queries.GetProjectById;
using TaskManagementSystem.Application.Features.Projects.Queries.GetProjects;
using TaskManagementSystem.Domain.Constants;

namespace TaskManagementSystem.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly ISender _sender;

    public ProjectsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> CreateProject(CreateProjectCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            result
        );
    }

    [HttpGet]
    public async Task<IActionResult> GetProjects(
        [FromQuery] GetProjectsQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(query, cancellationToken);

        return StatusCode(
            StatusCodes.Status200OK,
            result
        );
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetProjectById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetProjectByIdQuery(id), cancellationToken);

        return StatusCode(
            StatusCodes.Status200OK,
            result
        );
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> UpdateProject(
        Guid id,
        [FromBody] UpdateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProjectCommand(
        id,
        request.Name,
        request.Description,
        request.StartDate,
        request.EndDate,
        request.IsActive);

        await _sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> DeleteProject(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteProjectCommand(id), cancellationToken);
        return NoContent();
    }
}