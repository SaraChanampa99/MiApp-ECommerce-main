using Microsoft.EntityFrameworkCore;
using MiApp.Domain.Entities;
using MiApp.Domain.Interfaces;
using MiApp.Domain.ValueObjects;
using MiApp.Infrastructure.Persistence;

namespace MiApp.Infrastructure.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext ctx) : base(ctx) { }

    public async Task<User?> GetByEmailAsync(
        string email, CancellationToken ct = default)
    {
        var emailVo = Email.Create(email);
        return await _ctx.Users
                         .FirstOrDefaultAsync(u => u.Email == emailVo, ct);
    }

    public async Task<bool> ExistsByEmailAsync(
        string email, CancellationToken ct = default)
    {
        var emailVo = Email.Create(email);
        return await _ctx.Users
                         .AnyAsync(u => u.Email == emailVo, ct);
    }
}
