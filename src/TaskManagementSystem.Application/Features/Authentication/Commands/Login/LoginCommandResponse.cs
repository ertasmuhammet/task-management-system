namespace TaskManagementSystem.Application.Features.Authentication.Commands.Login;

public record LoginCommandResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken
);