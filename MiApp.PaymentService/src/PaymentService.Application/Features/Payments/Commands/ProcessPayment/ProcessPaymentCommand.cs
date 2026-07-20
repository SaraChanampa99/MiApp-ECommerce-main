using MediatR;

namespace PaymentService.Application.Features.Payments.Commands.ProcessPayment;

// Contrato de entrada del servicio: coincide con el DTO que envía el e-commerce
public record ProcessPaymentCommand(Guid OrderId, decimal Amount)
    : IRequest<ProcessPaymentResponse>;
