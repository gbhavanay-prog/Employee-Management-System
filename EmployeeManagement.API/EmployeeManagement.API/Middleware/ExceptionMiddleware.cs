using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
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
            catch (OperationCanceledException)
                when (context.RequestAborted.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unhandled exception. TraceId: {TraceId}",
                    context.TraceIdentifier
                );

                if (context.Response.HasStarted)
                {
                    throw;
                }

                context.Response.Clear();

                var problem = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,

                    Title = "Internal Server Error",

                    Detail = "An unexpected error occurred. Please try again later.",

                    Instance = context.Request.Path
                };

                problem.Extensions["traceId"] =
                    context.TraceIdentifier;

                context.Response.StatusCode =
                    StatusCodes.Status500InternalServerError;

                await context.Response.WriteAsJsonAsync(
     problem,
     options: null,
     contentType: "application/problem+json",
     cancellationToken: context.RequestAborted
 );
            }
        }
    }
}