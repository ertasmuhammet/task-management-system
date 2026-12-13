using MediatR;

namespace TaskManagementSystem.Application.Features.Authentication.Commands.Logout;

public record LogoutCommand(
    string RefreshToken
) : IRequest;