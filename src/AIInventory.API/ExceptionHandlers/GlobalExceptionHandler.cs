using AIInventory.Application.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Diagnostics;

namespace AIInventory.API.ExceptionHandlers;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problemDetails = exception switch
        {
            ValidationException ex =>
                CreateValidationProblemDetails(ex),

            BadRequestException ex =>
                CreateProblemDetails(
                    StatusCodes.Status400BadRequest,
                    "Bad Request",
                    ex.Message,
                    "BAD_REQUEST"),

            NotFoundException ex =>
                CreateProblemDetails(
                    StatusCodes.Status404NotFound,
                    "Resource Not Found",
                    ex.Message,
                    "NOT_FOUND"),

            ConflictException ex =>
                CreateProblemDetails(
                    StatusCodes.Status409Conflict,
                    "Resource Conflict",
                    ex.Message,
                    "CONFLICT"),

            DbUpdateConcurrencyException =>
                CreateProblemDetails(
                    StatusCodes.Status409Conflict,
                    "Concurrency Conflict",
                    "The resource was modified by another request. " +
                    "Refresh the data and try again.",
                    "CONCURRENCY_CONFLICT"),

            DbUpdateException ex =>
                HandleDatabaseException(ex),

            _ => CreateProblemDetails(
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                "An unexpected error occurred.",
                "INTERNAL_SERVER_ERROR")
        };

        problemDetails.Instance =
            httpContext.Request.Path.Value;

        problemDetails.Extensions["traceId"] =
            Activity.Current?.Id
            ?? httpContext.TraceIdentifier;

        if (problemDetails.Status >= 500)
        {
            logger.LogError(
                exception,
                "Unhandled exception. TraceId: {TraceId}",
                httpContext.TraceIdentifier);
        }
        else
        {
            logger.LogWarning(
                "Request failed. Status: {StatusCode}, " +
                "ErrorCode: {ErrorCode}, TraceId: {TraceId}",
                problemDetails.Status,
                problemDetails.Extensions["errorCode"],
                httpContext.TraceIdentifier);
        }

        httpContext.Response.StatusCode =
            problemDetails.Status
            ?? StatusCodes.Status500InternalServerError;

        var written = await problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails,
                Exception = exception
            });

        if (!written)
        {
            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: cancellationToken);
        }

        return true;
    }

    private static ProblemDetails CreateProblemDetails(
        int statusCode,
        string title,
        string detail,
        string errorCode)
    {
        return new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Extensions =
            {
                ["errorCode"] = errorCode
            }
        };
    }

    private static ProblemDetails CreateValidationProblemDetails(
        ValidationException exception)
    {
        var errors = exception.Errors
            .GroupBy(x => x.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group
                    .Select(x => x.ErrorMessage)
                    .Distinct()
                    .ToArray());

        return new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Validation Failed",
            Detail = "One or more validation errors occurred.",
            Extensions =
            {
                ["errorCode"] = "VALIDATION_ERROR"
            }
        };
    }

    private static ProblemDetails HandleDatabaseException(
        DbUpdateException exception)
    {
        if (exception.InnerException is PostgresException postgres)
        {
            return postgres.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation =>
                    CreateProblemDetails(
                        StatusCodes.Status409Conflict,
                        "Duplicate Resource",
                        "A resource with the same unique value already exists.",
                        "DUPLICATE_RESOURCE"),

                PostgresErrorCodes.ForeignKeyViolation =>
                    CreateProblemDetails(
                        StatusCodes.Status409Conflict,
                        "Relationship Conflict",
                        "The operation conflicts with a related resource.",
                        "FOREIGN_KEY_CONFLICT"),

                _ => CreateDatabaseError()
            };
        }

        return CreateDatabaseError();
    }

    private static ProblemDetails CreateDatabaseError()
    {
        return CreateProblemDetails(
            StatusCodes.Status500InternalServerError,
            "Database Error",
            "An error occurred while processing the database operation.",
            "DATABASE_ERROR");
    }
}