using MediatR;
using MiApp.Application.Common.Exceptions;
using MiApp.Application.Interfaces;
using MiApp.Domain.Entities;
using MiApp.Domain.Interfaces;

namespace MiApp.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler
    : IRequestHandler<CreateOrderCommand, CreateOrderResponse>
{
    private readonly IOrderRepository _orderRepo;
    private readonly IProductRepository _productRepo;
    private readonly IPaymentClient _paymentClient;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderCommandHandler(
        IOrderRepository orderRepo,
        IProductRepository productRepo,
        IPaymentClient paymentClient,
        IUnitOfWork unitOfWork)
    {
        _orderRepo     = orderRepo;
        _productRepo   = productRepo;
        _paymentClient = paymentClient;
        _unitOfWork    = unitOfWork;
    }

    public async Task<CreateOrderResponse> Handle(
        CreateOrderCommand cmd,
        CancellationToken ct)
    {
        // 1. Crear la orden y agregar los ítems (las reglas viven en el dominio)
        var order = new Order(cmd.UserId);

        foreach (var item in cmd.Items)
        {
            var product = await _productRepo.GetByIdAsync(item.ProductId, ct)
                ?? throw new NotFoundException(nameof(Product), item.ProductId);

            order.AddItem(product, item.Quantity);
        }

        // 2. Guardar la orden en Pending ANTES de cobrar:
        //    así la orden existe aunque el PaymentService falle
        await _orderRepo.AddAsync(order, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        // 3. Pedirle al PaymentService que procese el pago
        order.Confirm();   // Pending -> Confirmed (solo en memoria)

        PaymentResult payment;
        try
        {
            payment = await _paymentClient.ProcessPaymentAsync(
                order.Id, order.Total.Amount, ct);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            // El PaymentService está caído o no respondió a tiempo:
            // no guardamos el Confirmed, la orden queda Pending en la base
            // y se puede reintentar con PUT /api/orders/{id} { "action": "Confirm" }
            return new CreateOrderResponse(
                order.Id,
                order.Total.Amount,
                "Pending",
                "La orden se creó, pero el servicio de pagos no está disponible. " +
                "Reintentá la confirmación más tarde.");
        }

        // 4. El estado final depende SOLO de la respuesta del PaymentService
        if (payment.IsApproved)
            order.MarkAsPaid();
        else
            order.RejectPayment();

        await _unitOfWork.SaveChangesAsync(ct);

        return new CreateOrderResponse(
            order.Id,
            order.Total.Amount,
            order.Status.ToString(),
            $"Resultado del pago: {payment.Status}. Transacción: {payment.TransactionId}");
    }
}
