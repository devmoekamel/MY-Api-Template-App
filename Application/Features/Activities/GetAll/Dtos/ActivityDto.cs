using Ping.Domain.Entities;

namespace Ping.Application.Features.Activities.GetAll.Dtos;
public class ActivityDto
{
    public string Id { get; set; } 
    public string Emoji { get; set; } 
    public string Name { get; set; } 
    public string Description { get; set; } 
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime StartTime { get; set; }
    public string Username { get; set; }

    public bool ByUser { get; set; }
    public string UserImage { get; set; }
}

