namespace PaymentService.Application.Features.Payments.Commands.ProcessPayment;

// Contrato de salida: { status, transactionId } como pide la consigna
public record ProcessPaymentResponse(string Status, string TransactionId);
