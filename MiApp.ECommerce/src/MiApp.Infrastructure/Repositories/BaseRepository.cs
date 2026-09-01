using Microsoft.EntityFrameworkCore;
using MiApp.Domain.Entities;
using MiApp.Domain.Interfaces;
using MiApp.Infrastructure.Persistence;

namespace MiApp.Infrastructure.Repositories;

public class BaseRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly ApplicationDbContext _ctx;

    public BaseRepository(ApplicationDbContext ctx) => _ctx = ctx;

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _ctx.Set<T>().FindAsync(new object[] { id }, ct);

    public virtual async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default)
        => await _ctx.Set<T>().AsNoTracking().ToListAsync(ct);

    // Los repositorios SOLO modifican el change tracker.
    // Quien persiste es IUnitOfWork.SaveChangesAsync(), llamado desde el Handler.
    public virtual async Task AddAsync(T entity, CancellationToken ct = default)
        => await _ctx.Set<T>().AddAsync(entity, ct);

    public virtual Task UpdateAsync(T entity, CancellationToken ct = default)
    {
        _ctx.Set<T>().Update(entity);
        return Task.CompletedTask;
    }

    public virtual Task DeleteAsync(T entity, CancellationToken ct = default)
    {
        _ctx.Set<T>().Remove(entity);
        return Task.CompletedTask;
    }
}
