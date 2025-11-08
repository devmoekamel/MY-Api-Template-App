
namespace Ping.Middleware;
public class UserLogMiddlerware : IMiddleware
{
    private readonly ILogger<UserLogMiddlerware> _logger;

    public UserLogMiddlerware(ILogger<UserLogMiddlerware> logger)
    {
        _logger = logger;
    }
    public Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var userAgent = context.Request.Headers["User-Agent"].ToString();
        var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown IP";
        _logger.LogInformation($"Request to {context.Request.Path} from IP: {ipAddress}, User-Agent: {userAgent}");
        return next(context);
    }
}

