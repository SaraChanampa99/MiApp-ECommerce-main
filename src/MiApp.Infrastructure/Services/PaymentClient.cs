using System.Net.Http.Json;
using MiApp.Application.Interfaces;

namespace MiApp.Infrastructure.Services;

/// <summary>
/// Cliente HTTP tipado hacia el PaymentService.
/// Se registra con AddHttpClient (IHttpClientFactory): nunca hacemos new HttpClient().
/// La BaseAddress y el timeout se configuran en el registro (appsettings).
/// </summary>
public class PaymentClient : IPaymentClient
{
    private readonly HttpClient _http;

    public PaymentClient(HttpClient http) => _http = http;

    public async Task<PaymentResult> ProcessPaymentAsync(
        Guid orderId, decimal amount, CancellationToken ct = default)
    {
        // DTOs propios del contrato: NO exponemos entidades de dominio por HTTP
        var request = new PaymentRequestDto(orderId, amount);

        var response = await _http.PostAsJsonAsync("api/payments/process", request, ct);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<PaymentResponseDto>(ct)
            ?? throw new HttpRequestException("El PaymentService devolvió una respuesta vacía.");

        return new PaymentResult(body.Status, body.TransactionId);
    }

    // Contrato de request/response con el PaymentService (System.Text.Json)
    private record PaymentRequestDto(Guid OrderId, decimal Amount);
    private record PaymentResponseDto(string Status, string TransactionId);
}
