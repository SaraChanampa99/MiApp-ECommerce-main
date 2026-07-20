using MediatR;
using PaymentService.Application.Features.Payments.Queries.GetAllPayments;

namespace PaymentService.Application.Features.Payments.Queries.GetPaymentById;

public record GetPaymentByIdQuery(Guid Id) : IRequest<PaymentDto>;
