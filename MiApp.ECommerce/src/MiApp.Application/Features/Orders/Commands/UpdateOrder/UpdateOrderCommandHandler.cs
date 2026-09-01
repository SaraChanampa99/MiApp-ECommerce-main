using MediatR;
using MiApp.Application.Common.Exceptions;
using MiApp.Application.Interfaces;
using MiApp.Domain.Entities;
using MiApp.Domain.Exceptions;
using MiApp.Domain.Interfaces;

namespace MiApp.Application.Features.Orders.Commands.UpdateOrder;

public class UpdateOrderCommandHandler
    : IRequestHandler<UpdateOrderCommand, UpdateOrderResponse>
{
    private readonly IOrderRepository _orderRepo;
    private readonly IPaymentClient _paymentClient;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateOrderCommandHandler(
        IOrderRepository orderRepo,
        IPaymentClient paymentClient,
        IUnitOfWork unitOfWork)
    {
        _orderRepo     = orderRepo;
        _paymentClient = paymentClient;
        _unitOfWork    = unitOfWork;
    }

    public async Task<UpdateOrderResponse> Handle(
        UpdateOrderCommand cmd,
        CancellationToken ct)
    {
        // WithItems: Confirm() valida que la orden tenga al menos un ítem
        var order = await _orderRepo.GetByIdWithItemsAsync(cmd.OrderId, ct)
            ?? throw new NotFoundException(nameof(Order), cmd.OrderId);

        var action = cmd.Action.ToLowerInvariant();

        if (action == "confirm")
            return await ConfirmWithPaymentAsync(order, ct);

        if (action == "cancel")
        {
            Try(() => order.Cancel());
            await _unitOfWork.SaveChangesAsync(ct);
            return new UpdateOrderResponse(order.Id, order.Status.ToString(),
                "Orden cancelada exitosamente");
        }

        throw new ValidationException(new[]
        {
            new FluentValidation.Results.ValidationFailure(
                "Action", "La acción debe ser 'Confirm' o 'Cancel'")
        });
    }

    /// <summary>
    /// Al confirmar, el e-commerce le pide al PaymentService que procese el pago
    /// y actúa según la respuesta: Paid o PaymentRejected.
    /// </summary>
    private async Task<UpdateOrderResponse> ConfirmWithPaymentAsync(
        Order order, CancellationToken ct)
    {
        Try(() => order.Confirm());  // valida estado e ítems (regla en el dominio)

        PaymentResult payment;
        try
        {
            payment = await _paymentClient.ProcessPaymentAsync(
                order.Id, order.Total.Amount, ct);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            // El PaymentService está caído o tardó demasiado (timeout).
            // NO guardamos nada: la orden queda Pending en la BD y se puede reintentar.
            return new UpdateOrderResponse(
                order.Id,
                "Pending",
                "El servicio de pagos no está disponible en este momento. " +
                "La orden sigue Pending; reintentá la confirmación más tarde.");
        }

        if (payment.IsApproved)
        {
            order.MarkAsPaid();
            await _unitOfWork.SaveChangesAsync(ct);
            return new UpdateOrderResponse(order.Id, order.Status.ToString(),
                $"Pago aprobado. Transacción: {payment.TransactionId}");
        }

        order.RejectPayment();
        await _unitOfWork.SaveChangesAsync(ct);
        return new UpdateOrderResponse(order.Id, order.Status.ToString(),
            $"Pago rechazado por el servicio de pagos. Transacción: {payment.TransactionId}");
    }

    // Traduce DomainException -> ValidationException (respuesta 400 con detalle)
    private static void Try(Action domainAction)
    {
        try
        {
            domainAction();
        }
        catch (DomainException ex)
        {
            throw new ValidationException(new[]
            {
                new FluentValidation.Results.ValidationFailure("Action", ex.Message)
            });
        }
    }
}
