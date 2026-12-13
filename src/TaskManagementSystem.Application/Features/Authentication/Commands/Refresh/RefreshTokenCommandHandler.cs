using MediatR;
using Microsoft.Extensions.Logging;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;
using TaskManagementSystem.Application.Abstractions.Security;
using TaskManagementSystem.Application.Abstractions.Security.Models;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Features.Authentication.Commands.Refresh;

public class RefreshTokenCommandHandler
    : IRequestHandler<RefreshTokenCommand, RefreshTokenCommandResponse>
{
    private const string InvalidTokenMessage =
        "Refresh token geçersiz veya süresi dolmuş.";

    private readonly IRefreshTokenReadRepository _refreshTokenReadRepository;
    private readonly IRefreshTokenWriteRepository _refreshTokenWriteRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenGenerator _refreshTokenGenerator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<RefreshTokenCommandHandler> _logger;

    public RefreshTokenCommandHandler(
        IRefreshTokenReadRepository refreshTokenReadRepository,
        IRefreshTokenWriteRepository refreshTokenWriteRepository,
        IJwtTokenService jwtTokenService,
        IRefreshTokenGenerator refreshTokenGenerator,
        IUnitOfWork unitOfWork,
        ILogger<RefreshTokenCommandHandler> logger)
    {
        _refreshTokenReadRepository = refreshTokenReadRepository;
        _refreshTokenWriteRepository = refreshTokenWriteRepository;
        _jwtTokenService = jwtTokenService;
        _refreshTokenGenerator = refreshTokenGenerator;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<RefreshTokenCommandResponse> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        var tokenHash = _refreshTokenGenerator.Hash(request.RefreshToken);

        var refreshToken =
            await _refreshTokenReadRepository
                .GetByTokenHashWithUserAndRoleAsync(
                    tokenHash,
                    tracking: true,
                    cancellationToken);

        if (refreshToken is null)
        {
            throw new UnauthorizedException(InvalidTokenMessage);
        }

        // Daha önce kullanılmış (iptal edilmiş) bir token tekrar geldiyse
        // token büyük ihtimalle çalınmıştır. Güvenlik için kullanıcının
        // tüm oturumları kapatılır.
        if (refreshToken.IsRevoked)
        {
            await RevokeAllActiveTokensAsync(
                refreshToken.UserId,
                cancellationToken);

            throw new UnauthorizedException(InvalidTokenMessage);
        }

        if (refreshToken.Expires <= DateTime.UtcNow ||
            !refreshToken.User.IsActive)
        {
            throw new UnauthorizedException(InvalidTokenMessage);
        }

        var accessToken =
            _jwtTokenService.GenerateAccessToken(
                new AccessTokenRequest(
                    refreshToken.User.Id,
                    refreshToken.User.Email,
                    refreshToken.User.Role.Name));

        refreshToken.IsRevoked = true;

        var generatedRefreshToken =
            _refreshTokenGenerator.Generate();

        var newRefreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            TokenHash = _refreshTokenGenerator.Hash(generatedRefreshToken.Token),
            Expires = generatedRefreshToken.ExpiresAtUtc,
            IsRevoked = false,
            UserId = refreshToken.User.Id
        };

        await _refreshTokenWriteRepository.AddAsync(
            newRefreshToken);

        try
        {
            await _unitOfWork.SaveChangesAsync(
                cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            // Aynı token aynı anda iki istekte kullanıldı;
            // yalnızca ilk istek başarılı olur.
            throw new UnauthorizedException(InvalidTokenMessage);
        }

        return new RefreshTokenCommandResponse(
            accessToken.Token,
            accessToken.ExpiresAtUtc,
            generatedRefreshToken.Token);
    }

    private async Task RevokeAllActiveTokensAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var revokedTokenCount =
            await _refreshTokenWriteRepository.RevokeAllActiveByUserIdAsync(
                userId,
                cancellationToken);

        _logger.LogWarning(
            "Revoked refresh token reuse detected for user {UserId}. " +
            "{TokenCount} active tokens were revoked.",
            userId,
            revokedTokenCount);
    }
}
