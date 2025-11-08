using MediatR;
using Ping.Application.Features.Common.Activities.Queries;
using Ping.Domain.Enums;
using Ping.Infrastructure.Persistence.UnitOfWork;
using Ping.Shared.Models;

namespace Ping.Application.Features.Activities.Update.Commands;
public record UpdateActivityOrchestrator(long Id, string Name, string Emoji, string Description) :IRequest<RequestResult<string>>;
public class UpdateActivityOrchestratorHandler : IRequestHandler<UpdateActivityOrchestrator, RequestResult<string>>
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;
    public UpdateActivityOrchestratorHandler(IMediator mediator, IUnitOfWork unitOfWork)
    {
        _mediator = mediator;
        this._unitOfWork = unitOfWork;
    }
    public async Task<RequestResult<string>> Handle(UpdateActivityOrchestrator request, CancellationToken cancellationToken)
    {
      var IsExist =   await _mediator.Send(new CheckActivityByIdQuery(request.Id));
        if(IsExist is false)
        {
            return RequestResult<string>.Failure(errorCode:ErrorCode.ActivityNotFound, "Activity Not Found");
        }
        await _unitOfWork.BeginTransaction();
       await _mediator.Send(new UpdateActivityCommand(request.Id,request.Name,request.Emoji,request.Description ));
        await _unitOfWork.CommitTransactionAsync();
        return RequestResult<string>.Success("Activity updated successfully");
    }
}

