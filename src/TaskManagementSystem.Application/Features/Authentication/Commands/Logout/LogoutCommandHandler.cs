using MediatR;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Abstractions.Security;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;

namespace TaskManagementSystem.Application.Features.Authentication.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand>
{
    private readonly IRefreshTokenReadRepository _refreshTokenReadRepository;
    private readonly IRefreshTokenGenerator _refreshTokenGenerator;
    private readonly IUnitOfWork _unitOfWork;

    public LogoutCommandHandler(
        IRefreshTokenReadRepository refreshTokenReadRepository,
        IRefreshTokenGenerator refreshTokenGenerator,
        IUnitOfWork unitOfWork)
    {
        _refreshTokenReadRepository = refreshTokenReadRepository;
        _refreshTokenGenerator = refreshTokenGenerator;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
    LogoutCommand request,
    CancellationToken cancellationToken)
    {
        var refreshToken =
            await _refreshTokenReadRepository
                .GetByTokenHashWithUserAndRoleAsync(
                    _refreshTokenGenerator.Hash(request.RefreshToken),
                    tracking: true,
                    cancellationToken);

        if (refreshToken is null ||
            refreshToken.IsRevoked)
        {
            return;
        }

        refreshToken.IsRevoked = true;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}