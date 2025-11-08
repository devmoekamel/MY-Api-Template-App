using MediatR;
using Ping.Domain.Entities;
using Ping.Infrastructure.Persistence.Repository;
using Ping.Shared.Models;

namespace Ping.Application.Features.Activities.Update.Commands;
public record UpdateActivityCommand(long Id,string Name ,string Emoji , string Description):IRequest<Unit>;


public class UpdateActivityCommandHandler : IRequestHandler<UpdateActivityCommand, Unit>
{
    private readonly UserState _UserState;

    private readonly IRepository<Activity> _activityRepository;
    public UpdateActivityCommandHandler(UserState userState, IRepository<Activity> activityRepository)
    {
        _UserState = userState;
        _activityRepository = activityRepository;
    }
    public async Task<Unit> Handle(UpdateActivityCommand request, CancellationToken cancellationToken)
    {
        _activityRepository.UpdatePartial(new Activity
        {
            Id = request.Id,
            Name = request.Name,
            Description = request.Description,
            Emoji = request.Emoji
        },
        nameof(Activity.Name),
        nameof(Activity.Description),
        nameof(Activity.Emoji));

        return await Unit.Task;
    }
}