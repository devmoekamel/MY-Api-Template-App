using MediatR;
using Ping.Domain.Entities;
using Ping.Infrastructure.Persistence.Repository;
using Ping.Shared.Models;

namespace Ping.Application.Features.Activities.End.Commands;
public record EndActivityCommand(long Id):IRequest<Unit>;

public class EndActivityCommandHandler : IRequestHandler<EndActivityCommand, Unit>
{

    UserState _userstate;
    IRepository<Activity> _activityRepository;
    public EndActivityCommandHandler(UserState userstate, IRepository<Activity> activityRepository)
    {
        _userstate = userstate;
        _activityRepository = activityRepository;
    }
    public async Task<Unit> Handle(EndActivityCommand request, CancellationToken cancellationToken)
    {

         _activityRepository.UpdatePartial(new Activity
        {
            Id = request.Id,
            EndTime = DateTime.UtcNow
        }, nameof(Activity.EndTime));

        return await Unit.Task;
    }
}

