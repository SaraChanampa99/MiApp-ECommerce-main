using PaymentService.Domain.Enums;
using PaymentService.Domain.Exceptions;

namespace PaymentService.Domain.Entities;

public class Payment
{
    // Regla de negocio del servicio (explícita y documentada en el README):
    // se aprueba todo pago con monto menor a 100.000; el resto se rechaza.
    public const decimal ApprovalLimit = 100_000m;

    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string TransactionId { get; private set; } = string.Empty;
    public DateTime ProcessedAt { get; private set; }

    private Payment() { }  // para serialización / ORMs

    /// <summary>
    /// Factory method: la decisión de aprobar o rechazar VIVE EN EL DOMINIO,
    /// no en el handler ni en el controller.
    /// </summary>
    public static Payment Process(Guid orderId, decimal amount)
    {
        if (orderId == Guid.Empty)
            throw new DomainException("El OrderId es obligatorio.");
        if (amount <= 0)
            throw new DomainException("El monto debe ser mayor a cero.");

        return new Payment
        {
            Id            = Guid.NewGuid(),
            OrderId       = orderId,
            Amount        = amount,
            Status        = amount < ApprovalLimit
                                ? PaymentStatus.Approved
                                : PaymentStatus.Rejected,
            TransactionId = GenerateTransactionId(),
            ProcessedAt   = DateTime.UtcNow
        };
    }

    private static string GenerateTransactionId()
        => $"TX-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
}
