
using Microsoft.EntityFrameworkCore;
using Ping.Infrastructure.Persistence.DBContext;
using System.Transactions;

namespace Ping.Infrastructure.Persistence.UnitOfWork;
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDBContext context;

    public UnitOfWork(ApplicationDBContext Context)
    {
        context = Context;
    }

    public async Task BeginTransaction()
    {
        context.Database.CloseConnection();
        var transaction = context.Database.CurrentTransaction;
        if (transaction is not null || !context.Database.CanConnect())
            return;
        await context.Database.BeginTransactionAsync();

    }

    public async Task CommitTransactionAsync()
    {
        var transaction = context.Database.CurrentTransaction;
        if (transaction is null)
            return;

        try
        {
          await  context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await RollbackTransactionAsync();
            throw;
        }
    }

    public void Dispose()
    {
        var transaction = context?.Database?.CurrentTransaction;
        if (transaction is not null)
            context.Database.CloseConnection();

        context?.Dispose();
    }

    public async Task RollbackTransactionAsync()
    {
        var transaction = context.Database.CurrentTransaction;
        if (transaction is null)
            return;
        await transaction.RollbackAsync();
        context.ChangeTracker.Clear();
    }   

  
}

