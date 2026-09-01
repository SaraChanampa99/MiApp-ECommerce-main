using System.Net;
using System.Text.Json;
using MiApp.Application.Common.Exceptions;
using MiApp.Domain.Exceptions;
using NotFoundException = MiApp.Application.Common.Exceptions.NotFoundException;
using ValidationException = MiApp.Application.Common.Exceptions.ValidationException;

namespace MiApp.WebApi.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
    {
        _next   = next;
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
            _logger.LogError(ex, "Error no manejado: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context, Exception ex)
    {
        var (statusCode, title, errors) = ex switch
        {
            NotFoundException e => (
                HttpStatusCode.NotFound,
                e.Message,
                (IDictionary<string, string[]>?)null),

            ValidationException e => (
                HttpStatusCode.BadRequest,
                "Error de validación",
                e.Errors),

            DomainException e => (
                HttpStatusCode.BadRequest,
                e.Message,
                (IDictionary<string, string[]>?)null),

            _ => (
                HttpStatusCode.InternalServerError,
                "Ocurrió un error interno.",
                null)
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode  = (int)statusCode;

        var response = new
        {
            status = (int)statusCode,
            title,
            errors
        };

        var json = JsonSerializer.Serialize(response,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        await context.Response.WriteAsync(json);
    }
}