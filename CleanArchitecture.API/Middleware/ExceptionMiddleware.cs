using Microsoft.EntityFrameworkCore;
using ProductService.Application.Exceptions;
using System.Net;
using System.Text.Json;

namespace ProductService.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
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
                _logger.LogError(ex, "Unhandled exception occurred: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var statusCode = ex switch
            {
                NotFoundException => HttpStatusCode.NotFound,
                DomainValidationException => HttpStatusCode.BadRequest,
                BusinessRuleException => HttpStatusCode.BadRequest,
                DatabaseOperationException => HttpStatusCode.Conflict,
                InfrastructureOperationException => HttpStatusCode.InternalServerError,
                DbUpdateConcurrencyException => HttpStatusCode.Conflict,
                DbUpdateException => HttpStatusCode.InternalServerError,
                _ => HttpStatusCode.InternalServerError
            };

            var response = new
            {
                type = $"https://httpstatuses.com/{(int)statusCode}",
                title = ex.GetType().Name,
                status = (int)statusCode,
                detail = _env.IsDevelopment() ? ex.Message : "An unexpected error occurred",
                traceId = context.TraceIdentifier
            };

            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json";

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
