using MediatR;
using Ping.Application.Features.Auth.Register.Queries;
using Ping.Application.Features.Common.Auth.Dtos;
using Ping.Domain.Enums;
using Ping.Infrastructure.Persistence.UnitOfWork;
using Ping.Shared.Models;

namespace Ping.Application.Features.Auth.Register.Commands;
public record RegisterOrchestrator(string Email ,string Name ,string Password) :IRequest<RequestResult<string>>;

public class RegisterOrchestratorHandler : IRequestHandler<RegisterOrchestrator, RequestResult<string>>
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork unitOfWork;

    public RegisterOrchestratorHandler(IMediator mediator, IUnitOfWork UnitOfWork)
    {
        _mediator = mediator;
        unitOfWork = UnitOfWork;
    }
    public async Task<RequestResult<string>> Handle(RegisterOrchestrator request, CancellationToken cancellationToken)
    {
        var checkUser = await _mediator.Send(new CheckUserByEmailQuery(request.Email));
        if(checkUser)
            return RequestResult<string>.Failure(ErrorCode.UserAlreadyExists);
      

       await unitOfWork.BeginTransaction();

        await _mediator.Send(new RegisterCommand(Name: request.Name, Password: request.Password, Email: request.Email));

        await unitOfWork.CommitTransactionAsync();

        
            await unitOfWork.RollbackTransactionAsync();
        
        return RequestResult<string>.Success("User Registered Successfully");

    }
}


