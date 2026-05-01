using CoolCycle_Backend.Domain.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CoolCycle_Backend.Presentation.Infrastructure;

public static class CustomResults
{
    public static IActionResult Problem(Result result)
    {
        if (result.IsSuccess)
        {
            throw new InvalidOperationException();
        }

        return new ObjectResult(new ProblemDetails
        {
            Title = GetTitle(result.Error),
            Type = GetType(result.Error.Type),
            Status = GetStatusCode(result.Error.Type),
            Extensions = GetErrors(result)!
        })
        {
            StatusCode = GetStatusCode(result.Error.Type)
        };

        static string GetTitle(Error error) =>
            error.Type switch
            {
                ErrorType.Validation => error.Code,
                ErrorType.Problem => error.Code,
                ErrorType.NotFound => error.Code,
                ErrorType.Conflict => error.Code,
                ErrorType.Unauthorized => "Unauthorized",
                _ => "Server failure"
            };

        static string GetType(ErrorType errorType) =>
            errorType switch
            {
                ErrorType.Validation => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                ErrorType.Problem => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                ErrorType.NotFound => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                ErrorType.Conflict => "https://tools.ietf.org/html/rfc7231#section-6.5.8",
                ErrorType.Unauthorized => "https://tools.ietf.org/html/rfc7235#section-3.1",
                _ => "https://tools.ietf.org/html/rfc7231#section-6.6.1"
            };

        static int GetStatusCode(ErrorType errorType) =>
            errorType switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                _ => StatusCodes.Status500InternalServerError
            };

        static Dictionary<string, object?>? GetErrors(Result result)
        {
            if (result.Error.Type != ErrorType.Validation)
            {
                return null;
            }

            if (result.Error is ValidationError validationError)
            {
                return new Dictionary<string, object?>
                {
                    { "errors", result.Error.Code },
                    { "details", validationError.Errors.Select(error => error.Code).ToArray() }
                };
            }

            return new Dictionary<string, object?>
            {
                { "errors", result.Error.Code }
            };
        }
    }
}
