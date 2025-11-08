using Microsoft.EntityFrameworkCore;
using Ping.Infrastructure.Persistence.DBContext;

namespace Ping.Extention;
public static class PersistenceExtensions
{

    public static void ConfigurePersistence(this IServiceCollection Services, IWebHostEnvironment environment,IConfiguration configuration)
    {
        Services.AddDbContext<ApplicationDBContext>(options =>
         {
             options.UseNpgsql(configuration.GetConnectionString("db"));
             options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
             if(environment.IsDevelopment())
             {
                 options.LogTo(Console.WriteLine,LogLevel.Information);
             }

         });
    }
}

