
using MediatR;
using Ping.Application.Features.Auth.Login.Commands;

namespace Ping.EndPoints.Auth.Login;
public class LoginEndPoint : EndPointDefinition
{
    public override void DefineEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPost("/User/login", async (LoginRequest request, IMediator _mediator) =>
        {
            var result = await _mediator.Send(new LoginOrchestrator(Email: request.Email, Password: request.Password));
            return Results.Ok(result);
        })
         .WithTags("User");

    }
}
