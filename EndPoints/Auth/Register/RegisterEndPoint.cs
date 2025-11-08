
using MediatR;
using Ping.Application.Features.Auth.Register.Commands;

namespace Ping.EndPoints.Auth.Register;
public class RegisterEndPoint : EndPointDefinition
{
    public override void DefineEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPost("/User/Register", async (RegisterRequest request, IMediator _mediator) =>
        {
            var result = await _mediator.Send(new RegisterOrchestrator(Email: request.Email, Password: request.Password,Name:request.Name));
            return Results.Ok(result);
        })
         .WithTags("User");
    }
}
