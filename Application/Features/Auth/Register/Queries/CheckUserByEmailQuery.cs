using LinqKit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Ping.Domain.Entities;
using Ping.Infrastructure.Persistence.Repository;
using System.Linq.Expressions;

namespace Ping.Application.Features.Auth.Register.Queries;
public record CheckUserByEmailQuery(string Email) : IRequest<bool>;


public class CheckUserByEmailQueryHandler : IRequestHandler<CheckUserByEmailQuery, bool>
{

    readonly IRepository<ApplicationUser> _userRepository;
    public CheckUserByEmailQueryHandler(IRepository<ApplicationUser> userRepository)
    {
        _userRepository = userRepository;
    }
    public async Task<bool> Handle(CheckUserByEmailQuery request, CancellationToken cancellationToken)
    {
        var Predicate = CreatePrediacate(request);

        var result = await _userRepository.Get(Predicate).AnyAsync(cancellationToken);

        return result;

    }

    private ExpressionStarter<ApplicationUser> CreatePrediacate(CheckUserByEmailQuery request)
    {
        var predicate = PredicateBuilder.New<ApplicationUser>(true);
        predicate.And(predicate => predicate.Email == request.Email);
        return  predicate;
    }
}

