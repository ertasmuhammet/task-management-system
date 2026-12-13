using MediatR;

namespace TaskManagementSystem.Application.Features.Users.Commands.CreateUser;

public record CreateUserCommand(
    string UserName,
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber,
    string Password,
    string RoleName
) : IRequest<CreateUserCommandResponse>;