namespace TaskManagementSystem.Domain.Constants;

// Alan uzunluklarının tek kaynağı.
// Hem EF Core konfigürasyonları (veritabanı kolonları) hem de
// FluentValidation kuralları bu değerleri kullanır.

public static class ProjectConstraints
{
    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 1000;
}

public static class TaskItemConstraints
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 2000;
}

public static class TaskCommentConstraints
{
    public const int ContentMaxLength = 2000;
}

public static class UserConstraints
{
    public const int UserNameMaxLength = 50;
    public const int FirstNameMaxLength = 100;
    public const int LastNameMaxLength = 100;
    public const int EmailMaxLength = 150;
    public const int PhoneNumberMaxLength = 20;
    public const int PasswordHashMaxLength = 500;
    public const int PasswordMinLength = 8;
}

public static class RoleConstraints
{
    public const int NameMaxLength = 50;
    public const int DescriptionMaxLength = 250;
}

public static class RefreshTokenConstraints
{
    // SHA-256 özeti, 64 karakterlik hex metin olarak saklanır.
    public const int TokenHashMaxLength = 64;
}
