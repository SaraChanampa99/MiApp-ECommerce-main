using Microsoft.EntityFrameworkCore;
using MiApp.Domain.Interfaces;
using MiApp.Domain.Entities;
using MiApp.Infrastructure.Persistence;

namespace MiApp.Infrastructure.Repositories;

public class ProductRepository : BaseRepository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext ctx) : base(ctx) { }

    public async Task<IReadOnlyList<Product>> GetActiveProductsAsync(
        CancellationToken ct = default)
        => await _ctx.Products
                     .AsNoTracking()
                     .Where(p => p.IsActive)
                     .ToListAsync(ct);

    public async Task<bool> ExistsByNameAsync(
        string name, CancellationToken ct = default)
        => await _ctx.Products
                     .AnyAsync(p => p.Name == name, ct);
}