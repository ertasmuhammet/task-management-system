namespace TaskManagementSystem.Application.Abstractions.Security.Models;

public record AccessTokenRequest(
     Guid UserId,
     string Email ,
     string Role
);