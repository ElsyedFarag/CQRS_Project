using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace CQRS.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IHostEnvironment _environment;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                await HandleExceptionAsync(context, exception);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var (statusCode, errors) = MapException(exception);

            if (statusCode == HttpStatusCode.InternalServerError)
            {
                _logger.LogError(exception, "Unhandled exception processing {Method} {Path}",
                    context.Request.Method, context.Request.Path);
            }
            else
            {
                _logger.LogWarning("Handled exception ({StatusCode}) processing {Method} {Path}: {Message}",
                    (int)statusCode, context.Request.Method, context.Request.Path, exception.Message);
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var payload = new
            {
                succeeded = false,
                errors,
                stackTrace = _environment.IsDevelopment() ? exception.StackTrace : null
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(payload, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
        }

        private static (HttpStatusCode StatusCode, string[] Errors) MapException(Exception exception) => exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                validationEx.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}").ToArray()),

            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, new[] { "You are not authorized to perform this action." }),

            KeyNotFoundException => (HttpStatusCode.NotFound, new[] { exception.Message }),

            DbUpdateException => (HttpStatusCode.Conflict,
                new[] { "This action conflicts with existing data — related records may still reference this item, or a duplicate value was submitted." }),

            _ => (HttpStatusCode.InternalServerError, new[] { "An unexpected error occurred. Please try again later." })
        };
    }

    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder app) =>
            app.UseMiddleware<GlobalExceptionMiddleware>();
    }
}
