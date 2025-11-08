using MediatR;
using Microsoft.IdentityModel.Tokens;
using Ping.Application.Features.Common.Auth.Dtos;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Ping.Application.Features.Common.Auth.Commands;
public record GenerateJwtTokenCommand(UserDto UserData):IRequest<string>;


public class GenerateJwtTokenCommandHandler : IRequestHandler<GenerateJwtTokenCommand, string>
{
    private readonly IConfiguration _configuration;

    public GenerateJwtTokenCommandHandler(IConfiguration Configuration)
    {
        _configuration = Configuration;
    }
    public Task<string> Handle(GenerateJwtTokenCommand request, CancellationToken cancellationToken)
    {
        var JwtSettings =  _configuration.GetSection("JwtSettings");
        var SecretKey = JwtSettings["SecretKey"];
        var user = request.UserData;
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, ((int)user.Role).ToString()) 
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: JwtSettings["Issuer"],
            audience: JwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(1),
            signingCredentials: creds
        );

        return Task.FromResult( new JwtSecurityTokenHandler().WriteToken(token));
    }
}
