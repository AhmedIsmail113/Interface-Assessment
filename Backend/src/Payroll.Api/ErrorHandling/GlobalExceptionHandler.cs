using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Payroll.Application.Exceptions;

namespace Payroll.Api.ErrorHandling
{
    public class GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            ProblemDetails problem = CreateProblem(exception);
            if (problem.Status == StatusCodes.Status500InternalServerError)
            {
                logger.LogError(exception, "Unhandled error for {Method} {Path}.", httpContext.Request.Method, httpContext.Request.Path);
            }

            httpContext.Response.StatusCode = problem.Status!.Value;
            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problem
            });
        }

        private static ProblemDetails CreateProblem(Exception exception) => exception switch
        {
            ValidationException validation => new ValidationProblemDetails(GroupByField(validation)) { Status = StatusCodes.Status400BadRequest },
            UnauthorizedAccessException => CreateProblem(StatusCodes.Status401Unauthorized, exception.Message),
            ForbiddenException => CreateProblem(StatusCodes.Status403Forbidden, exception.Message),
            NotFoundException => CreateProblem(StatusCodes.Status404NotFound, exception.Message),
            AlreadyExistsException => CreateProblem(StatusCodes.Status409Conflict, exception.Message),
            BusinessRuleException => CreateProblem(StatusCodes.Status422UnprocessableEntity, exception.Message),
            // Two requests can pass the duplicate check at the same time. The database then rejects the second one.
            DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } }
                => CreateProblem(StatusCodes.Status409Conflict, "A record with the same unique value already exists."),
            _ => CreateProblem(StatusCodes.Status500InternalServerError, "An unexpected error occurred. Please try again later.")
        };

        private static ProblemDetails CreateProblem(int statusCode, string detail) => new() { Status = statusCode, Detail = detail };

        private static Dictionary<string, string[]> GroupByField(ValidationException exception)
            => exception.Errors
                .GroupBy(failure => JsonNamingPolicy.CamelCase.ConvertName(failure.PropertyName))
                .ToDictionary(group => group.Key, group => group.Select(failure => failure.ErrorMessage).ToArray());
    }
}
