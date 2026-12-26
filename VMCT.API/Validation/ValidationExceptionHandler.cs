using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace VMCT.API.Validation;

public sealed class ValidationExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ValidationException validationException)
            return false;

        var errors = validationException.Errors
            .GroupBy(failure => failure.PropertyName)
            .ToDictionary(group => group.Key, group => group.Select(failure => failure.ErrorMessage).ToArray());
        var statusCode = validationException.Errors.Any(failure =>
                failure.ErrorCode is "EmailAlreadyExists" or "LoginIdentifierAlreadyExists")
            ? StatusCodes.Status409Conflict
            : StatusCodes.Status400BadRequest;

        httpContext.Response.StatusCode = statusCode;
        await Results.ValidationProblem(errors, statusCode: statusCode).ExecuteAsync(httpContext);
        return true;
    }
}
