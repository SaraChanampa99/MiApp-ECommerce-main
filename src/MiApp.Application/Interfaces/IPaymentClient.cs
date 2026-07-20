namespace MiApp.Application.Interfaces;

/// <summary>
/// Puerto hacia el PaymentService (segundo servicio).
/// Application define QUÉ necesita; Infrastructure define CÓMO (HttpClient).
/// </summary>
public interface IPaymentClient
{
    Task<PaymentResult> ProcessPaymentAsync(
        Guid orderId, decimal amount, CancellationToken ct = default);
}

/// <summary>Resultado del intento de pago devuelto por el PaymentService.</summary>
public record PaymentResult(string Status, string TransactionId)
{
    public bool IsApproved => Status.Equals("Approved", StringComparison.OrdinalIgnoreCase);
}
