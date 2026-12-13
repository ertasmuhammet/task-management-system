namespace TaskManagementSystem.Application.Abstractions.Security.Models;

public record RefreshTokenResult(
    string Token,
    DateTime ExpiresAtUtc);