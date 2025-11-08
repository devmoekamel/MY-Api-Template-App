using MediatR;
using Ping.Application.Features.Activities.Create.Commands;
using Ping.Infrastructure.Persistence.UnitOfWork;
using Ping.Shared.Models;

namespace Ping.Application.Features.Activities.Start.Commands;
public record StrartActivityOrchestrator(string Emoji, string Name, double Longitude, double Latitude, string Description) :IRequest<RequestResult<string>>;

public class StrartActivityOrchestratorHandler : IRequestHandler<StrartActivityOrchestrator, RequestResult<string>>
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;

    public StrartActivityOrchestratorHandler(IMediator mediator, IUnitOfWork unitOfWork)
    {
        _mediator = mediator;
        this._unitOfWork = unitOfWork;
    }
    public async Task<RequestResult<string>> Handle(StrartActivityOrchestrator request, CancellationToken cancellationToken)
    {
      await _unitOfWork.BeginTransaction();

       await _mediator.Send(new StrartActivityCommand(Name: request.Name, Emoji: request.Emoji, Description: request.Description, Latitude: request.Latitude, Longitude: request.Longitude));

      await _unitOfWork.CommitTransactionAsync();

        return RequestResult<string>.Success("Activity started successfully");
    }
}


