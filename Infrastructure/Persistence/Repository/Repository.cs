
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Ping.Domain;
using Ping.Infrastructure.Persistence.DBContext;
using Ping.Shared.Models;
using System.Linq.Expressions;

namespace Ping.Infrastructure.Persistence.Repository;
public class Repository<T> : IRepository<T> where T : BaseEntity, new()
{
    public ApplicationDBContext _context;
    private readonly DbSet<T> _dbSet;
    UserState _userState;
    public Repository(ApplicationDBContext context, UserState userState)
    {
        _context = context;
        _dbSet = context.Set<T>();
        _userState = userState;
    }
    public async Task AddAsync(T Entity)
    {
        Entity.CreatedAt = DateTime.UtcNow;
        Entity.IsDeleted = false;
        Entity.CreatedBy = _userState.Id; 
     await _context.Set<T>().AddAsync(Entity);

    }

    public IQueryable<T> Get(Expression<Func<T?, bool>> predicate = null)
    {
        return predicate == null ? _dbSet.Where(entity => !entity.IsDeleted) : _dbSet.Where(entity => !entity.IsDeleted).Where(predicate);
    }

    public void UpdatePartial(T entity, params string[] UpdatedProperties)
    {
       var LocalEntity =  _context.Set<T>().Local.FirstOrDefault(x => x.Id == entity.Id);
        EntityEntry entry; 
        if(LocalEntity is  null)
        {
            entry = _context.Entry(entity);
        }
        else
        {
            entry = _context.ChangeTracker.Entries<T>().FirstOrDefault(x => x.Entity.Id == entity.Id);
        }
        foreach (var Prop in entry.Properties)
        {
            if(UpdatedProperties.Contains(Prop.Metadata.Name))
            {
                Prop.IsModified = true;
                Prop.CurrentValue = entity.GetType().GetProperty(Prop.Metadata.Name).GetValue(entity);
            }
        }

        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = _userState.Id;


    }
}

