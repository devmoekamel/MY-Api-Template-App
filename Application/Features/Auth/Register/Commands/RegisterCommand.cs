using MediatR;
using Ping.Domain.Entities;
using Ping.Domain.Enums;
using Ping.Infrastructure.Persistence.Repository;
namespace Ping.Application.Features.Auth.Register.Commands;
public record RegisterCommand(string Name,string Email,string Password):IRequest<Unit>;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Unit>
{
    IRepository<ApplicationUser> _userRepository;
    public RegisterCommandHandler(IRepository<ApplicationUser> userRepository)
    {
        _userRepository = userRepository;
    }
    public async Task<Unit> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {

      await  _userRepository.AddAsync(new ApplicationUser
        {
            Name = request.Name,
            UserName = $"{request.Name}-{Guid.NewGuid().ToString().Substring(0,5)}",
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = UserRoles.User,
            
        });
        return await Unit.Task;

       }
}
