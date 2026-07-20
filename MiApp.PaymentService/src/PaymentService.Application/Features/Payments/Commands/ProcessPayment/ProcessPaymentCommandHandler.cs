using MediatR;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Application.Features.Payments.Commands.ProcessPayment;

public class ProcessPaymentCommandHandler
    : IRequestHandler<ProcessPaymentCommand, ProcessPaymentResponse>
{
    private readonly IPaymentRepository _repo;

    public ProcessPaymentCommandHandler(IPaymentRepository repo) => _repo = repo;

    public async Task<ProcessPaymentResponse> Handle(
        ProcessPaymentCommand cmd,
        CancellationToken ct)
    {
        // La regla de aprobación/rechazo vive en la entidad Payment, no acá
        var payment = Payment.Process(cmd.OrderId, cmd.Amount);

        await _repo.AddAsync(payment, ct);

        return new ProcessPaymentResponse(
            payment.Status.ToString(),
            payment.TransactionId);
    }
}
