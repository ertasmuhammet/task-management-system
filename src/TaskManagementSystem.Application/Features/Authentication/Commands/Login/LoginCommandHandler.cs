using MediatR;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Abstractions.Security;
using TaskManagementSystem.Application.Abstractions.Security.Models;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;

namespace TaskManagementSystem.Application.Features.Authentication.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginCommandResponse>
{
    private readonly IUserReadRepository _userReadRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenGenerator _refreshTokenGenerator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRefreshTokenWriteRepository _refreshTokenWriteRepository;

    public LoginCommandHandler(
        IUserReadRepository userReadRepository,
        IRefreshTokenWriteRepository refreshTokenWriteRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IRefreshTokenGenerator refreshTokenGenerator,
        IUnitOfWork unitOfWork)
    {
        _userReadRepository = userReadRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _refreshTokenGenerator = refreshTokenGenerator;
        _unitOfWork = unitOfWork;
        _refreshTokenWriteRepository = refreshTokenWriteRepository;
    }

    public async Task<LoginCommandResponse> Handle(
        LoginCommand command,
        CancellationToken cancellationToken = default)
    {
        var user = await _userReadRepository.GetByEmailWithRoleAsync(
            command.Email.Trim(),
            false, 
            cancellationToken);

        if (user is null || !user.IsActive)
            throw new UnauthorizedException("E-posta veya parola hatalı.");

        var isPasswordValid = _passwordHasher.Verify(command.Password, user.PasswordHash);

        if (!isPasswordValid)
            throw new UnauthorizedException("E-posta veya parola hatalı.");

        var accessToken = _jwtTokenService.GenerateAccessToken(
            new AccessTokenRequest(
                user.Id,
                user.Email,
                user.Role.Name
            ));

        var generatedRefreshToken = _refreshTokenGenerator.Generate();

        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            TokenHash = _refreshTokenGenerator.Hash(generatedRefreshToken.Token),
            Expires = generatedRefreshToken.ExpiresAtUtc,
            IsRevoked = false,
            UserId = user.Id
        };

        await _refreshTokenWriteRepository.AddAsync(refreshToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new LoginCommandResponse(
            accessToken.Token,
            accessToken.ExpiresAtUtc,
            generatedRefreshToken.Token);
    }
}