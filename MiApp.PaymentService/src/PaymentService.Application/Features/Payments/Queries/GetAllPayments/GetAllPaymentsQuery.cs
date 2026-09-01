using MediatR;

namespace PaymentService.Application.Features.Payments.Queries.GetAllPayments;

public record GetAllPaymentsQuery() : IRequest<List<PaymentDto>>;
