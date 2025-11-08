namespace Ping.Infrastructure.Persistence.UnitOfWork;
public interface IUnitOfWork :IDisposable
{

    Task BeginTransaction();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();

}

