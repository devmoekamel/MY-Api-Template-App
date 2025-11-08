namespace Ping.Application.Features.Common.Auth.Dtos;
public class AuthenticatedUserDto
{
    public string Token { get; set; }
    
    public DateTime ExpirationDate { get; set; }
}

