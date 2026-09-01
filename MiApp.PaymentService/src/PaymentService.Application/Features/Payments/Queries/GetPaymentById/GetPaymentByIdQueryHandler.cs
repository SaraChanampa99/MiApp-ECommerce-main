using MediatR;
using PaymentService.Application.Common.Exceptions;
using PaymentService.Application.Features.Payments.Queries.GetAllPayments;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Application.Features.Payments.Queries.GetPaymentById;

public class GetPaymentByIdQueryHandler
    : IRequestHandler<GetPaymentByIdQuery, PaymentDto>
{
    private readonly IPaymentRepository _repo;

    public GetPaymentByIdQueryHandler(IPaymentRepository repo) => _repo = repo;

    public async Task<PaymentDto> Handle(
        GetPaymentByIdQuery query,
        CancellationToken ct)
    {
        var p = await _repo.GetByIdAsync(query.Id, ct)
            ?? throw new NotFoundException(nameof(Payment), query.Id);

        return new PaymentDto(
            p.Id, p.OrderId, p.Amount,
            p.Status.ToString(), p.TransactionId, p.ProcessedAt);
    }
}
