using TaskManagementSystem.Application.Abstractions.Security.Models;

namespace TaskManagementSystem.Application.Abstractions.Security;

public interface IJwtTokenService
{
    AccessTokenResult GenerateAccessToken(AccessTokenRequest request);
}