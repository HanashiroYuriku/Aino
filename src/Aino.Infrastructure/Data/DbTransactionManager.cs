using Aino.Application.Abstractions;
using Microsoft.EntityFrameworkCore.Storage;

namespace Aino.Infrastructure.Data;

public class DbTransactionManager : IDbTransactionManager, IDisposable
{
    private readonly ApplicationDbContext _ctx;
    private IDbContextTransaction? _tx;

    public DbTransactionManager(ApplicationDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_tx != null) return;
        _tx = await _ctx.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_tx == null) throw new InvalidOperationException("No Transaction Running");

        try
        {
            await _tx.CommitAsync(cancellationToken);
        }
        finally
        {
            await _tx.DisposeAsync();
            _tx = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_tx == null) return;

        try
        {
            await _tx.RollbackAsync(cancellationToken);
        }
        finally
        {
            await _tx.DisposeAsync();
            _tx = null;
        }
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _ctx.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _tx?.Dispose();
    }
}