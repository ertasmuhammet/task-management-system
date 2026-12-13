using MediatR;
namespace TaskManagementSystem.Application.Features.Authentication.Commands.Refresh;

public record RefreshTokenCommand(
    string RefreshToken
) : IRequest<RefreshTokenCommandResponse>;