using Employee_Management_System.Models;
using Employee_Management_System.Exceptions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Employee_Management_System.Middleware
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
                _logger.LogError(ex, "Unhandled exception");
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var response = context.Response;
            response.ContentType = "application/json";

            var error = new ErrorResponse();

            switch (exception)
            {
                case ValidationException fv:
                    response.StatusCode = StatusCodes.Status400BadRequest;
                    error.StatusCode = response.StatusCode;
                    error.Message = "Validation failed";
                    error.Errors = fv.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage).ToArray() as string[]);
                    break;

                case BadRequestException br:
                    response.StatusCode = StatusCodes.Status400BadRequest;
                    error.StatusCode = response.StatusCode;
                    error.Message = br.Message;
                    break;

                case NotFoundException nf:
                    response.StatusCode = StatusCodes.Status404NotFound;
                    error.StatusCode = response.StatusCode;
                    error.Message = nf.Message;
                    break;

                case UnauthorizedAccessException _:
                    response.StatusCode = StatusCodes.Status401Unauthorized;
                    error.StatusCode = response.StatusCode;
                    error.Message = "Unauthorized";
                    break;

                case DbUpdateException dbEx:
                    // DB error (FK violation, etc.)
                    response.StatusCode = StatusCodes.Status409Conflict;
                    error.StatusCode = response.StatusCode;
                    error.Message = "Database update error";
                    if (_env.IsDevelopment()) error.Details = dbEx.InnerException?.Message ?? dbEx.Message;
                    break;

                default:
                    response.StatusCode = StatusCodes.Status500InternalServerError;
                    error.StatusCode = response.StatusCode;
                    error.Message = "An unexpected error occurred.";
                    if (_env.IsDevelopment()) error.Details = exception.ToString();
                    break;
            }

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var json = JsonSerializer.Serialize(error, options);
            await response.WriteAsync(json);
        }
    }
}
