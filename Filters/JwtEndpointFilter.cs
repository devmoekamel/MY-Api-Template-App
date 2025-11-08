
using Microsoft.AspNetCore.Http;
using Ping.Domain.Enums;
using Ping.Shared.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Ping.Filters;
public class JwtEndpointFilter : IEndpointFilter
{
    ILogger<JwtEndpointFilter> _logger;
    UserState _userState;
    IConfiguration _configuration;
    public JwtEndpointFilter(ILogger<JwtEndpointFilter> logger, UserState userState, IConfiguration configuration)
    {
        _logger = logger;
        _userState = userState;
        _configuration = configuration;
    }
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var httpContext = context.HttpContext;
        if (!httpContext.Request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            _logger.LogWarning("Authorization header is missing");
            return Results.Unauthorized();
        }
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.ToString().StartsWith("Bearer "))
        {
            _logger.LogWarning("Invalid Authorization header format");
            return Results.Unauthorized();
        }

        var user = httpContext.User;
        if (user?.Identity?.IsAuthenticated == true)
        {
            _userState.Id = long.TryParse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0;
            _userState.UserName = user.FindFirst(ClaimTypes.Name)?.Value;

            _userState.Role = int.TryParse(user.FindFirst(ClaimTypes.Role)?.Value, out var role) ? role : 0;


            

            _logger.LogInformation("UserState set for {User}", _userState.UserName);
            return  await next(context);

        }
        else
        {
            return Results.Unauthorized();


        }
    }
}
