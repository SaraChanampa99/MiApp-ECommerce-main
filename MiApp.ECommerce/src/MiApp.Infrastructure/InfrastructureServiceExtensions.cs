using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiApp.Application.Interfaces;
using MiApp.Domain.Interfaces;
using MiApp.Infrastructure.Persistence;
using MiApp.Infrastructure.Repositories;
using MiApp.Infrastructure.Services;

namespace MiApp.Infrastructure;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // DbContext — Scoped: una instancia por request HTTP
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("DefaultConnection")));

        // Unit of Work — misma instancia de DbContext que los repositorios (Scoped)
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Repositorios — Scoped: una instancia por request HTTP
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        // Seguridad — JWT
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IPasswordService, BcryptPasswordService>();

        // Cliente HTTP tipado hacia el PaymentService (IHttpClientFactory).
        // BaseAddress sale de appsettings — nunca hardcodeada.
        services.AddHttpClient<IPaymentClient, PaymentClient>(client =>
        {
            client.BaseAddress = new Uri(configuration["Services:Payment"]!);
            client.Timeout     = TimeSpan.FromSeconds(10);
        });

        return services;
    }
}
