using Ping.Domain.Enums;
using Ping.Filters;
using Ping.Shared.Models;

public static class EndpointRoleFilterExtensions
{
    public static TBuilder RequireJwtRole<TBuilder>(this TBuilder builder, UserRoles role)
        where TBuilder : IEndpointConventionBuilder
    {
        return builder.AddEndpointFilterFactory((context, next) =>
        {
            var logger = context.ApplicationServices.GetRequiredService<ILogger<JwtEndpointFilter>>();
            var userState = context.ApplicationServices.GetRequiredService<UserState>();
            var configuration = context.ApplicationServices.GetRequiredService<IConfiguration>();

            

            // 👇 manually provide the enum
            var filter = new JwtEndpointFilter(logger, userState, configuration);



            return invocationContext => filter.InvokeAsync(invocationContext, next);
        });
    }
}
