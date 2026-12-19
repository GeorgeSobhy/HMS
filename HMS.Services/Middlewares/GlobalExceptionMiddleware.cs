using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Linq;
using HMS.Services.Exceptions;

namespace HMS.Services.Middlewares;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(
      HttpContext context,
      Exception exception)
    {
        if (context.Response.HasStarted)
        {
            _logger.LogError(
                exception,
                "Unhandled exception occurred after the response had already started.");

            return;
        }

        _logger.LogError(exception, "Unhandled exception occurred.");

        context.Response.Clear();
        context.Response.ContentType = "application/problem+json";

        if (exception is ValidationException validationException)
        {
            var errors = validationException.Errors
                .GroupBy(error =>
                    string.IsNullOrWhiteSpace(error.PropertyName)
                        ? string.Empty
                        : error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .Select(error => error.ErrorMessage)
                        .Distinct()
                        .ToArray());

            var problemDetails = new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "One or more validation errors occurred.",
                Instance = context.Request.Path
            };

            context.Response.StatusCode = StatusCodes.Status400BadRequest;

            await context.Response.WriteAsJsonAsync(problemDetails);

            return;
        }

        if (exception is BadHttpRequestException badRequestException)
        {
            var problemDetails = new ProblemDetails
            {
                Status = badRequestException.StatusCode,
                Title = "Bad request.",
                Detail = badRequestException.Message,
                Instance = context.Request.Path
            };

            context.Response.StatusCode = badRequestException.StatusCode;

            await context.Response.WriteAsJsonAsync(problemDetails);

            return;
        }

        if (exception is AppException appException)
        {
            var problemDetails = new ProblemDetails
            {
                Status = appException.StatusCode,
                Title = "Request failed.",
                Detail = appException.Message,
                Instance = context.Request.Path
            };

            context.Response.StatusCode = appException.StatusCode;

            await context.Response.WriteAsJsonAsync(problemDetails);

            return;
        }

        var internalServerError = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "An unexpected error occurred.",
            Instance = context.Request.Path
        };

        context.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        await context.Response.WriteAsJsonAsync(internalServerError);
    }
}
