using Microsoft.EntityFrameworkCore;
using MiApp.Application.Interfaces;
using MiApp.Domain.Entities;
using MiApp.Domain.ValueObjects;

namespace MiApp.Infrastructure.Persistence;

/// <summary>
/// Seed inicial: aplica migraciones y crea un usuario Admin si no existe.
/// Así los endpoints [Authorize(Roles="Admin")] son alcanzables desde el arranque.
/// </summary>
public static class DbSeeder
{
    public const string AdminEmail    = "admin@miapp.com";
    public const string AdminPassword = "Admin123!";

    public static async Task SeedAsync(
        ApplicationDbContext ctx, IPasswordService passwordService)
    {
        await ctx.Database.MigrateAsync();

        var adminEmail = Email.Create(AdminEmail);
        var exists = await ctx.Users.AnyAsync(u => u.Email == adminEmail);
        if (exists) return;

        var admin = new User(AdminEmail, "Administrador", passwordService.Hash(AdminPassword));
        admin.MakeAdmin();

        ctx.Users.Add(admin);
        await ctx.SaveChangesAsync();
    }
}
