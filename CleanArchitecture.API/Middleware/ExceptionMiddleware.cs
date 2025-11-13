using ProductService.Application.Exceptions;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;
using ValidationException = ProductService.Application.Exceptions.ValidationException;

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
                    ValidationException => HttpStatusCode.BadRequest,
                    ArgumentException => HttpStatusCode.BadRequest,
                    _ => HttpStatusCode.InternalServerError
                };

                var response = new
                {
                    title = ex.GetType().Name,
                    status = (int)statusCode,
                    detail = _env.IsDevelopment() ? ex.Message : "An unexpected error occurred"
                };

                context.Response.StatusCode = (int)statusCode;
                context.Response.ContentType = "application/json";

                return context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }

