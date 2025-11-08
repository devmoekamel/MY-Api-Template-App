using Ping.Domain.Enums;

namespace Ping.Domain.Entities;
public class ApplicationUser : BaseEntity
{


    public string? Image { get; set; }
    public string UserName { get; set; }

    public string Name { get; set; }

    public string Email { get; set; }

    public string? PasswordHash { get; set; }

    public UserRoles Role { get; set; }

    public double? Longitude { get; set; }
    public double? Latitude { get; set; }

    public bool IsVerified { get; set; }
    public string? VerficationCode {get;set;}

    public ICollection<Activity> Activities { get; set; }

}

