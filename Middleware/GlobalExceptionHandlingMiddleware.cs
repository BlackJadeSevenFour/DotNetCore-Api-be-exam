using System.Net;
using System.Text.Json;

namespace SpringExam.Middleware
{
    /// <summary>
    /// Global exception handling middleware
    /// </summary>
    public class GlobalExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

        public GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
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
                _logger.LogError(ex, "An unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            
            var response = context.Response;
            var errorResponse = new
            {
                message = exception.Message,
                statusCode = (int)HttpStatusCode.InternalServerError,
                timestamp = DateTime.UtcNow
            };

            switch (exception)
            {
                case ArgumentException:
                case InvalidOperationException:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    errorResponse = new
                    {
                        message = exception.Message,
                        statusCode = (int)HttpStatusCode.BadRequest,
                        timestamp = DateTime.UtcNow
                    };
                    break;
                case KeyNotFoundException:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    errorResponse = new
                    {
                        message = exception.Message,
                        statusCode = (int)HttpStatusCode.NotFound,
                        timestamp = DateTime.UtcNow
                    };
                    break;
                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    errorResponse = new
                    {
                        message = "An internal server error occurred. Please try again later.",
                        statusCode = (int)HttpStatusCode.InternalServerError,
                        timestamp = DateTime.UtcNow
                    };
                    break;
            }

            var jsonResult = JsonSerializer.Serialize(errorResponse);
            await context.Response.WriteAsync(jsonResult);
        }
    }
}
