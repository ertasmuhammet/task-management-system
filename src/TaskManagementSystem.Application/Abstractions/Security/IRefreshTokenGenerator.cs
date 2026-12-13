using TaskManagementSystem.Application.Abstractions.Security.Models;

namespace TaskManagementSystem.Application.Abstractions.Security;

public interface IRefreshTokenGenerator
{
    RefreshTokenResult Generate();

    // Token veritabanına düz metin olarak değil, bu özet (hash) olarak kaydedilir.
    string Hash(string token);
}