namespace TaskManagementSystem.Application.Abstractions.Security.Models;

public record AccessTokenResult(
    string Token,
    DateTime ExpiresAtUtc);