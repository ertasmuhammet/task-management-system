namespace TaskManagementSystem.Application.Common.Exceptions;

// Kaydedilmek istenen satır, okunduktan sonra başka bir işlem tarafından
// değiştirildiğinde fırlatılır (optimistic concurrency).
public class ConcurrencyConflictException : Exception
{
    public ConcurrencyConflictException(Exception innerException)
        : base("Kayıt başka bir işlem tarafından değiştirildi. Lütfen tekrar deneyin.", innerException)
    {
    }
}
