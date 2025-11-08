using MediatR;
using Microsoft.EntityFrameworkCore;
using Ping.Application.Features.Activities.GetAll.Dtos;
using Ping.Domain.Entities;
using Ping.Infrastructure.Persistence.Repository;
using Ping.Shared.Models;
using System.Linq.Expressions;

namespace Ping.Application.Features.Activities.GetAll.Queries;
public record GetAllActiviesQuery():IRequest<RequestResult<List<ActivityDto>>>;




public class GetAllActiviesQueryHandler : IRequestHandler<GetAllActiviesQuery, RequestResult<List<ActivityDto>>>
{
    IRepository<Activity> _activityRepository;
    private readonly UserState _userState;

    public GetAllActiviesQueryHandler(IRepository<Activity> activityRepository, UserState userState)
    {
        _activityRepository = activityRepository;
        _userState = userState;
    }

    public async Task<RequestResult<List<ActivityDto>>> Handle(GetAllActiviesQuery request, CancellationToken cancellationToken)
    {

      var Activities = await _activityRepository
                          .Get(x=>x.EndTime == null)
                        .Select(MaptoResponse())
                        .ToListAsync();
        return RequestResult<List<ActivityDto>>.Success(Activities);
    }

    private Expression<Func<Activity, ActivityDto>> MaptoResponse()
    {
        return ActivityDto => new ActivityDto
        {
            Id = ActivityDto.Id.ToString(),
            Name = ActivityDto.Name,
            Description = ActivityDto.Description,
            Emoji = ActivityDto.Emoji,
            Latitude = ActivityDto.Latitude??0 ,
            Longitude = ActivityDto.Longitude??0 ,
            StartTime = ActivityDto.StartTime,
            Username = ActivityDto.User.UserName,
            UserImage = ActivityDto.User.Image,
            ByUser = _userState.Id == ActivityDto.CreatedBy ?true : false
        };
    }
}

