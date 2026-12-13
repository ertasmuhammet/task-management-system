namespace TaskManagementSystem.Application.Common.Exceptions;

// Veritabanındaki bir benzersizlik kuralı (unique index) ihlal edildiğinde fırlatılır.
// Handler'daki "zaten var mı?" kontrolünü aynı anda gelen iki istek birlikte
// geçebilir; bu durumda son savunma hattı veritabanıdır.
public class DuplicateRecordException : Exception
{
    public string? ConstraintName { get; }

    public DuplicateRecordException(string? constraintName, Exception innerException)
        : base("Aynı bilgilere sahip bir kayıt zaten mevcut.", innerException)
    {
        ConstraintName = constraintName;
    }
}
