using MediatR;
using Ping.Domain.Entities;
using Ping.Infrastructure.Persistence.Repository;
using Ping.Shared.Models;

namespace Ping.Application.Features.Activities.Create.Commands;
public record StrartActivityCommand(string Emoji,string Name , double Longitude , double Latitude,string Description) :IRequest<Unit>;

public class StrartActivityCommandHandler : IRequestHandler<StrartActivityCommand, Unit>
{

    private IRepository<Activity> _activityRepository;
    private readonly UserState _userstate;

    public StrartActivityCommandHandler(IRepository<Activity> activityRepository, UserState userstate)
    {
        _activityRepository = activityRepository;
        _userstate = userstate;
    }
    public async Task<Unit> Handle(StrartActivityCommand request, CancellationToken cancellationToken)
    {
        await _activityRepository.AddAsync(new Activity
        {
            Emoji=request.Emoji,
            Name=request.Name,
            Longitude =request.Longitude,
            Latitude =request.Latitude,
            Description = request.Description,
            StartTime=DateTime.UtcNow,
            UserId= _userstate.Id
        });

        return await Unit.Task;
    }
}

