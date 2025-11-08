using LinqKit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Ping.Domain.Entities;
using Ping.Infrastructure.Persistence.Repository;
using Ping.Shared.Models;
using System.Linq.Expressions;

namespace Ping.Application.Features.Common.Activities.Queries;
public record CheckActivityByIdQuery(long Id) : IRequest<bool>;

public class CheckActivityByIdQueryHandler : IRequestHandler<CheckActivityByIdQuery, bool>
{
    private readonly IRepository<Activity> _activityRepository;
    private readonly UserState _userState;
    public CheckActivityByIdQueryHandler(IRepository<Activity> activityRepository, UserState userState)
    {
        _activityRepository = activityRepository;
        _userState = userState;
    }
    public async Task<bool> Handle(CheckActivityByIdQuery request, CancellationToken cancellationToken)
    {
        var Predicate = CreatePredicate(request);
        var IsExist = await _activityRepository
            .Get(Predicate)
            .AnyAsync(cancellationToken);

        return IsExist;
    }

    private ExpressionStarter<Activity> CreatePredicate(CheckActivityByIdQuery request)
    {
        var predicate = PredicateBuilder.New<Activity>(true);
        predicate = predicate.And(a => a.Id == request.Id);
        predicate = predicate.And(a => a.CreatedBy == _userState.Id);
        return predicate;
    }
}