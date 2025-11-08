using MediatR;
using Ping.Application.Features.Auth.Login.Queries;
using Ping.Application.Features.Common.Auth.Commands;
using Ping.Application.Features.Common.Auth.Dtos;
using Ping.Domain.Enums;
using Ping.Shared.Models;

namespace Ping.Application.Features.Auth.Login.Commands;
public record LoginOrchestrator(string Email, string Password) : IRequest<RequestResult<AuthenticatedUserDto>>;

public class LoginOrchestratorHandler : IRequestHandler<LoginOrchestrator, RequestResult<AuthenticatedUserDto>>
{
    private readonly IMediator _mediator;

    public LoginOrchestratorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<RequestResult<AuthenticatedUserDto>> Handle(LoginOrchestrator request, CancellationToken cancellationToken)
    {

        var UserDto = await _mediator.Send(new GetUserQuery(request.Email));
        if (UserDto is null)
            return RequestResult<AuthenticatedUserDto>.Failure(ErrorCode.UserNotFound);
        var IsCorrectPassword = BCrypt.Net.BCrypt.Verify(request.Password,UserDto.Password);

        if(IsCorrectPassword is false)
            return RequestResult<AuthenticatedUserDto>.Failure(ErrorCode.InvalidCredentials);

        var Token = await _mediator.Send(new GenerateJwtTokenCommand(UserDto));


        return RequestResult<AuthenticatedUserDto>.Success(new AuthenticatedUserDto
        {
            Token = Token
        });

    }
}


