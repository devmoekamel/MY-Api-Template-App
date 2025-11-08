using Ping.Domain.Enums;

namespace Ping.Application.Features.Common.Auth.Dtos;
public class UserDto
{

    public long Id { get; set; }
    public string Name { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public UserRoles Role { get; set; }
}

