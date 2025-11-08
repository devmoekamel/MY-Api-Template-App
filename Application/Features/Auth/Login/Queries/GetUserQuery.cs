using LinqKit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Ping.Application.Features.Common.Auth.Dtos;
using Ping.Domain.Entities;
using Ping.Infrastructure.Persistence.Repository;
using System.Linq.Expressions;

namespace Ping.Application.Features.Auth.Login.Queries;
public record GetUserQuery(string Email):IRequest<UserDto>;


public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserDto>
{
    IRepository<ApplicationUser> _userRepository;

    public GetUserQueryHandler(IRepository<ApplicationUser> userRepository)
    {
        _userRepository = userRepository;
    }
    public async Task<UserDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var Predicate = CreatePredicate(request);
        var UserDto = await _userRepository.Get(Predicate)
               .Select(x => new UserDto
               {
                   Id = x.Id ,
                   Name = x.Name,
                   UserName = x.UserName,
                   Role = x.Role,
                   Password = x.PasswordHash,
               }).FirstOrDefaultAsync();
        return UserDto; 
    }

    private ExpressionStarter<ApplicationUser> CreatePredicate(GetUserQuery request)
    {
        var predicate = PredicateBuilder.New<ApplicationUser>(true);
        predicate = predicate.And(x => x.Email == request.Email);
        return predicate;

    }
}
