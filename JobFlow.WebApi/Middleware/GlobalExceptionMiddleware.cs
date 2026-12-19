namespace JobFlow.WebApi.Middleware;

using JobFlow.Application.DTOs;

public class GlobalExceptionMiddleware( RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IHostEnvironment environment)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Method} {Path}",
                context.Request.Method, context.Request.Path);

            if (context.Response.HasStarted) throw;

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            var response = ApiResponse.Fail(
                500,
                "An unexpected error occurred",
                environment.IsDevelopment() ? ex.Message : null);

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}