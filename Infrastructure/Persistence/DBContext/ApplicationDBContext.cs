using Microsoft.EntityFrameworkCore;
using Ping.Domain.Entities;

namespace Ping.Infrastructure.Persistence.DBContext;
public class ApplicationDBContext : DbContext
{

    public DbSet<ApplicationUser> ApplicationUsers { get; set; }
    public DbSet<Activity> Activities { get; set; }

    public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
 
}

