using MediatR;
using Ping.Application.Features.Common.Activities.Queries;
using Ping.Domain.Enums;
using Ping.Infrastructure.Persistence.UnitOfWork;
using Ping.Shared.Models;

namespace Ping.Application.Features.Activities.End.Commands;
public record EndActivityOrchestrator(long Id):IRequest<RequestResult<string>>;    


public class EndActivityOrchestratorHandler : IRequestHandler<EndActivityOrchestrator, RequestResult<string>>
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;
    public EndActivityOrchestratorHandler(IMediator mediator, IUnitOfWork unitOfWork)
    {
        _mediator = mediator;
        this._unitOfWork = unitOfWork;
    }
    public async Task<RequestResult<string>> Handle(EndActivityOrchestrator request, CancellationToken cancellationToken)
    {
        var IsExist = await _mediator.Send(new CheckActivityByIdQuery(request.Id));
        if (IsExist is false)
        {
            return RequestResult<string>.Failure(errorCode: ErrorCode.ActivityNotFound, "Activity Not Found");
        }

        await _unitOfWork.BeginTransaction();
       await _mediator.Send(new EndActivityCommand(request.Id));
      await _unitOfWork.CommitTransactionAsync();
        return RequestResult<string>.Success("Activity ended successfully");
    }
}