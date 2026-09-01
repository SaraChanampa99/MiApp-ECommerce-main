using Microsoft.EntityFrameworkCore;
using MiApp.Domain.Entities;
using MiApp.Domain.Interfaces;
using MiApp.Infrastructure.Persistence;

namespace MiApp.Infrastructure.Repositories;

public class OrderRepository : BaseRepository<Order>, IOrderRepository
{
    public OrderRepository(ApplicationDbContext ctx) : base(ctx) { }

    public override async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken ct = default)
        => await _ctx.Orders
                     .AsNoTracking()
                     .Include(o => o.Items)
                     .ToListAsync(ct);

    public async Task<Order?> GetByIdWithItemsAsync(
        Guid id, CancellationToken ct = default)
        => await _ctx.Orders
                     .Include(o => o.Items)  // JOIN con OrderItems
                     .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<IReadOnlyList<Order>> GetByUserIdAsync(
        Guid userId, CancellationToken ct = default)
        => await _ctx.Orders
                     .AsNoTracking()
                     .Where(o => o.UserId == userId)
                     .OrderByDescending(o => o.CreatedAt)
                     .ToListAsync(ct);
}
