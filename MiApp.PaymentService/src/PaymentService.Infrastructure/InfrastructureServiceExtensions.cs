using Microsoft.Extensions.DependencyInjection;
using PaymentService.Domain.Interfaces;
using PaymentService.Infrastructure.Repositories;

namespace PaymentService.Infrastructure;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        // Singleton: el diccionario en memoria debe vivir mientras viva el servicio
        services.AddSingleton<IPaymentRepository, InMemoryPaymentRepository>();

        return services;
    }
}
