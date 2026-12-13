using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Application.Common.Exceptions;

namespace TaskManagementSystem.API.ExceptionHandling;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is ValidationException validationException)
        {
            await HandleValidationExceptionAsync(
                httpContext,
                validationException,
                cancellationToken);

            return true;
        }

        var (statusCode, title, detail) = exception switch
        {
            UnauthorizedException =>
                (
                    StatusCodes.Status401Unauthorized,
                    "Kimlik doğrulama başarısız",
                    exception.Message
                ),

            AlreadyExistsException or DuplicateRecordException =>
                (
                    StatusCodes.Status409Conflict,
                    "Kaynak çakışması",
                    "Aynı bilgilere sahip bir kayıt zaten mevcut."
                ),

            ConcurrencyConflictException =>
                (
                    StatusCodes.Status409Conflict,
                    "Eşzamanlılık çakışması",
                    exception.Message
                ),
            NotFoundException =>
                (
                    StatusCodes.Status404NotFound,
                    "Kaynak bulunamadı",
                    "İstenen kayıt bulunamadı."
                ),

            BusinessRuleException =>
                (
                    StatusCodes.Status409Conflict,
                    "İşlem gerçekleştirilemedi",
                    exception.Message
                ),

            ForbiddenException =>
                (
                    StatusCodes.Status403Forbidden,
                    "Yetkisiz Erişim",
                    exception.Message
                ),

            _ =>
                (
                    StatusCodes.Status500InternalServerError,
                    "Sunucu hatası",
                    "Beklenmeyen bir sunucu hatası oluştu."
                )
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(
                exception,
                "An unexpected error occurred.");
        }
        else
        {
            _logger.LogWarning(
                "{ExceptionType}: {Message}",
                exception.GetType().Name,
                exception.Message);
        }

        ProblemDetails problemDetails = new()
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);

        return true;
    }

    private static async Task HandleValidationExceptionAsync(
        HttpContext httpContext,
        ValidationException exception,
        CancellationToken cancellationToken)
    {
        Dictionary<string, string[]> errors =
            exception.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .Select(error => error.ErrorMessage)
                        .ToArray());

        ValidationProblemDetails problemDetails = new(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Doğrulama başarısız",
            Detail = "Bir veya daha fazla doğrulama hatası oluştu.",
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode =
            StatusCodes.Status400BadRequest;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);
    }
}