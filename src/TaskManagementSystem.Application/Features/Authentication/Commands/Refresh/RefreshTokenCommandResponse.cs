namespace TaskManagementSystem.Application.Features.Authentication.Commands.Refresh;

public record RefreshTokenCommandResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken
);