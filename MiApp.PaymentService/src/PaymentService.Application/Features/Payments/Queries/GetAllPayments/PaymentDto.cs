namespace PaymentService.Application.Features.Payments.Queries.GetAllPayments;

public record PaymentDto(
    Guid Id,
    Guid OrderId,
    decimal Amount,
    string Status,
    string TransactionId,
    DateTime ProcessedAt
);
