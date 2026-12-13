namespace TaskManagementSystem.Application.Abstractions.Authentication;

// JWT içinde kullanılan claim adları.
// Token'ı üreten (Infrastructure) ve okuyan (API) taraf aynı isimleri kullanır.
public static class AppClaimTypes
{
    public const string UserId = "sub";
    public const string Email = "email";
    public const string Role = "role";
}
