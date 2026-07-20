using System.Collections.Concurrent;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Infrastructure.Repositories;

/// <summary>
/// Persistencia EN MEMORIA (permitido por la consigna para servicios simples,
/// aclarado en el README). Se registra como Singleton para que los pagos
/// sobrevivan entre requests mientras el servicio esté levantado.
/// ConcurrentDictionary: seguro ante requests simultáneas.
/// </summary>
public class InMemoryPaymentRepository : IPaymentRepository
{
    private readonly ConcurrentDictionary<Guid, Payment> _payments = new();

    public Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        _payments.TryGetValue(id, out var payment);
        return Task.FromResult(payment);
    }

    public Task<IReadOnlyList<Payment>> GetAllAsync(CancellationToken ct = default)
    {
        IReadOnlyList<Payment> list = _payments.Values
            .OrderByDescending(p => p.ProcessedAt)
            .ToList();
        return Task.FromResult(list);
    }

    public Task AddAsync(Payment payment, CancellationToken ct = default)
    {
        _payments[payment.Id] = payment;
        return Task.CompletedTask;
    }
}
