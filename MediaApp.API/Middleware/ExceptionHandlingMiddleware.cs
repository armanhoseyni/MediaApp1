using System.Text.Json;
using MediaApp.Application.Common.Exceptions;
namespace MediaApp.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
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
                _logger.LogError(ex,
                    "Exception caught in middleware: {Message}", ex.Message);

                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            var (statusCode, message, errors) = exception switch
            {
                // 400 - validation errors from FluentValidation pipeline
                Application.Common.Exceptions.ValidationException ve => (
                    StatusCodes.Status400BadRequest,
                    "One or more validation errors occurred.",
                    ve.Errors.Select(e => e.ErrorMessage).ToArray()
                ),

                // 404 - entity not found
                NotFoundException nfe => (
                    StatusCodes.Status404NotFound,
                    nfe.Message,
                    Array.Empty<string>()
                ),

                // 403 - user doesn't have permission
                ForbiddenException fe => (
                    StatusCodes.Status403Forbidden,
                    fe.Message,
                    Array.Empty<string>()
                ),

                // 401 - not authenticated
                UnauthorizedAccessException => (
                    StatusCodes.Status401Unauthorized,
                    "You are not authorized to perform this action.",
                    Array.Empty<string>()
                ),

                // 500 - everything else
                _ => (
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred. Please try again later.",
                    Array.Empty<string>()
                )
            };

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var response = new
            {
                status = statusCode,
                message,
                errors,
                traceId = context.TraceIdentifier,
                timestamp = DateTime.UtcNow
            };

            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(json);
        }
    }
}
