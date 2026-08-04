using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace CustomersApi.Exceptions
{
    public class GlobalExceptionMiddleware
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
            catch (Exception exception)
            {
                await HandleExceptionAsync(context, exception);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var problem = new ProblemDetails();

            switch (exception)
            {
                case NotFoundException ex:
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;

                    problem.Status = StatusCodes.Status404NotFound;
                    problem.Title = "Resource not found";
                    problem.Detail = ex.Message;
                    break;

                case BadRequestException ex:
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

                    problem.Status = StatusCodes.Status400BadRequest;
                    problem.Title = "Bad request";
                    problem.Detail = ex.Message;
                    break;

                default:
                    _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                    problem.Status = StatusCodes.Status500InternalServerError;
                    problem.Title = "Internal server error";
                    problem.Detail = "An unexpected error occurred.";
                    break;
            }

            context.Response.ContentType = "application/problem+json";

            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}
