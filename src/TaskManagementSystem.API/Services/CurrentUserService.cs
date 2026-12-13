using TaskManagementSystem.Domain.Constants;
using System.Security.Claims;
using TaskManagementSystem.Application.Abstractions.Authentication;

namespace TaskManagementSystem.API.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId
    {
        get
        {
            var userIdClaim = _httpContextAccessor
                .HttpContext?
                .User
                .FindFirst(AppClaimTypes.UserId)?
                .Value;

            return Guid.TryParse(userIdClaim, out var userId)
                ? userId
                : null;
        }
    }

    public bool IsAdmin =>
    _httpContextAccessor.HttpContext?
        .User.IsInRole(RoleNames.Admin) == true;
}