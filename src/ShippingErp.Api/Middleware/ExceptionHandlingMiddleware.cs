using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using ShippingErp.Application.Common.Exceptions;
using ShippingErp.Domain.Common;
using ShippingErp.Domain.Shipments;
using ValidationException = ShippingErp.Application.Common.Exceptions.ValidationException;

namespace ShippingErp.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private const string ProblemJson = "application/problem+json";

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await WriteProblemAsync(context, ex);
        }
    }

    private async Task WriteProblemAsync(HttpContext context, Exception ex)
    {
        var (status, title, detail) = Map(ex);

        if (status >= StatusCodes.Status500InternalServerError)
            _logger.LogError(ex, "Unhandled exception processing {Method} {Path}", context.Request.Method, context.Request.Path);
        else
            _logger.LogInformation("Request rejected ({Status}) for {Method} {Path}: {Detail}",
                status, context.Request.Method, context.Request.Path, detail);

        ProblemDetails problem = ex is ValidationException ve
            ? new ValidationProblemDetails(ve.Errors.ToDictionary(e => e.Key, e => e.Value))
            : new ProblemDetails();

        problem.Status = status;
        problem.Title = title;
        problem.Detail = detail;
        problem.Instance = context.Request.Path;
        problem.Type = $"https://httpstatuses.io/{status}";
        problem.Extensions["traceId"] = context.TraceIdentifier;

        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = ProblemJson;

        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        await context.Response.WriteAsync(JsonSerializer.Serialize(problem, problem.GetType(), options));
    }

    private (int Status, string Title, string? Detail) Map(Exception ex) => ex switch
    {
        ValidationException => (StatusCodes.Status400BadRequest, "One or more validation errors occurred.", null),
        NotFoundException => (StatusCodes.Status404NotFound, "Resource not found.", ex.Message),
        DuplicateShipmentNumberException => (StatusCodes.Status409Conflict, "Duplicate shipment number.", ex.Message),
        ConcurrencyConflictException => (StatusCodes.Status409Conflict, "Concurrency conflict.", ex.Message),
        InvalidStatusTransitionException => (StatusCodes.Status409Conflict, "Invalid status transition.", ex.Message),
        DomainException => (StatusCodes.Status400BadRequest, "Business rule violation.", ex.Message),
        ArgumentException => (StatusCodes.Status400BadRequest, "Invalid request.", ex.Message),
        _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.",
              _env.IsDevelopment() ? ex.Message : null)
    };
}
