namespace TaskManagementSystem.API.Contracts.Users;

public record CreateUserRequest(
    string UserName,
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber,
    string Password,
    string RoleName
);