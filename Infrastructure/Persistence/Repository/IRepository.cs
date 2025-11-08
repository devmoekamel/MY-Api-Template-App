using Ping.Domain;
using System.Linq.Expressions;

namespace Ping.Infrastructure.Persistence.Repository;
public interface IRepository<T> where T : BaseEntity,new()
{
  Task AddAsync(T Entity);

  IQueryable<T> Get(Expression<Func<T?, bool>> predicate = null);
  void UpdatePartial(T Entity, params string[] UpdatedProperties);
}

