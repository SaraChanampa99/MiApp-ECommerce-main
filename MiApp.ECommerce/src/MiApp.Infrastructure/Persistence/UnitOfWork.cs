using MiApp.Domain.Interfaces;

namespace MiApp.Infrastructure.Persistence;

/// <summary>
/// Unidad de trabajo: agrupa todos los cambios de un caso de uso
/// en un único SaveChanges (una sola transacción).
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _ctx;

    public UnitOfWork(ApplicationDbContext ctx) => _ctx = ctx;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _ctx.SaveChangesAsync(cancellationToken);
}
