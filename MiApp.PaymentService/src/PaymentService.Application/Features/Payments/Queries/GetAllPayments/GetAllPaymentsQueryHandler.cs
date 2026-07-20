using MediatR;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Application.Features.Payments.Queries.GetAllPayments;

public class GetAllPaymentsQueryHandler
    : IRequestHandler<GetAllPaymentsQuery, List<PaymentDto>>
{
    private readonly IPaymentRepository _repo;

    public GetAllPaymentsQueryHandler(IPaymentRepository repo) => _repo = repo;

    public async Task<List<PaymentDto>> Handle(
        GetAllPaymentsQuery query,
        CancellationToken ct)
    {
        var payments = await _repo.GetAllAsync(ct);

        return payments
            .Select(p => new PaymentDto(
                p.Id, p.OrderId, p.Amount,
                p.Status.ToString(), p.TransactionId, p.ProcessedAt))
            .ToList();
    }
}
