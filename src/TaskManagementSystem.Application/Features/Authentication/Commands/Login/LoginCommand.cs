using MediatR;

namespace TaskManagementSystem.Application.Features.Authentication.Commands.Login;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<LoginCommandResponse>;