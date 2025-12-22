using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OrderService.Application.Exceptions;
using System.Net;
using System.Text.Json;

namespace OrderService.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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

        private Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            HttpStatusCode statusCode = ex switch
            {
                ValidationException => HttpStatusCode.BadRequest,
                NotFoundException => HttpStatusCode.NotFound,
                BusinessRuleException => HttpStatusCode.BadRequest,
                DatabaseOperationException => HttpStatusCode.Conflict,
                DbUpdateConcurrencyException => HttpStatusCode.Conflict,
                DbUpdateException => HttpStatusCode.Conflict,
                _ => HttpStatusCode.InternalServerError
            };

            _logger.LogError(ex, "Exception caught: {Type}", ex.GetType().Name);

            var response = new
            {
                type = $"https://httpstatuses.com/{(int)statusCode}",
                title = ex.GetType().Name,
                status = (int)statusCode,
                detail = ex.Message,
                errors = ex is ValidationException validationEx
                    ? validationEx.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).ToArray()
                        )
                    : new Dictionary<string, string[]>(), 
                operation = ex is DatabaseOperationException dbOpEx
                    ? dbOpEx.Operation
                    : string.Empty,
                traceId = context.TraceIdentifier
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
