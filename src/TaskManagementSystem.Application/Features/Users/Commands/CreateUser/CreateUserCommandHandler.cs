using TaskManagementSystem.Domain.Constants;
using MediatR;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Abstractions.Security;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Features.Users.Commands.CreateUser;

public class CreateUserCommandHandler
    : IRequestHandler<CreateUserCommand, CreateUserCommandResponse>
{
    private readonly IUserReadRepository _userReadRepository;
    private readonly IReadRepository<Role> _roleReadRepository;
    private readonly IUserWriteRepository _userWriteRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserCommandHandler(
        IUserReadRepository userReadRepository,
        IReadRepository<Role> roleReadRepository,
        IUserWriteRepository userWriteRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userReadRepository = userReadRepository;
        _roleReadRepository = roleReadRepository;
        _userWriteRepository = userWriteRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateUserCommandResponse> Handle(
        CreateUserCommand command,
        CancellationToken cancellationToken)
    {
        var email = command.Email.Trim();
        var userName = command.UserName.Trim();

        var emailExists = await _userReadRepository.AnyAsync(
            user => user.Email == email,
            false,
            cancellationToken);

        if (emailExists)
        {
            throw new AlreadyExistsException(
                "User",
                "Email",
                email);
        }

        var userNameExists = await _userReadRepository.AnyAsync(
            user => user.UserName == userName,
            false,
            cancellationToken);

        if (userNameExists)
        {
            throw new AlreadyExistsException(
                "User",
                "UserName",
                userName);
        }

        var roleName = command.RoleName.Equals(
            RoleNames.Admin,
            StringComparison.OrdinalIgnoreCase)
            ? RoleNames.Admin
            : RoleNames.User;

        var role = await _roleReadRepository.GetSingleAsync(
            r => r.Name == roleName,
            false,
            cancellationToken);

        if (role is null)
        {
            throw new NotFoundException("Role", roleName);
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            UserName = userName,
            FirstName = command.FirstName.Trim(),
            LastName = command.LastName.Trim(),
            Email = email,
            PhoneNumber = command.PhoneNumber,
            PasswordHash = _passwordHasher.Hash(command.Password),
            RoleId = role.Id,
            IsActive = true
        };

        await _userWriteRepository.AddAsync(user);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateUserCommandResponse(user.Id);
    }
}