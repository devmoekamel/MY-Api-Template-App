
namespace Ping.Middleware;
public class GlobalExceptionHandlerMiddleware : IMiddleware
{
    ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _logger = logger;
    }

    public async Task InvokeAsync( HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }catch(Exception ex)
        {
            _logger.LogWarning($"{ex.Message}");
            context.Response.StatusCode = 200;
            context.Response.ContentType = "application/json";
            var response = new { Message = "An unexpected error occurred." };
            await context.Response.WriteAsJsonAsync(response);
        }
    }
}

