using MediatR;
using MiApp.Application.Common.Exceptions;
using MiApp.Domain.Entities;
using MiApp.Domain.Interfaces;

namespace MiApp.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler
    : IRequestHandler<CreateOrderCommand, CreateOrderResponse>
{
    private readonly IOrderRepository _orderRepo;
    private readonly IProductRepository _productRepo;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderCommandHandler(
        IOrderRepository orderRepo,
        IProductRepository productRepo,
        IUnitOfWork unitOfWork)
    {
        _orderRepo   = orderRepo;
        _productRepo = productRepo;
        _unitOfWork  = unitOfWork;
    }

    public async Task<CreateOrderResponse> Handle(
        CreateOrderCommand cmd,
        CancellationToken ct)
    {
        var order = new Order(cmd.UserId);

        foreach (var item in cmd.Items)
        {
            var product = await _productRepo.GetByIdAsync(item.ProductId, ct)
                ?? throw new NotFoundException(nameof(Product), item.ProductId);

            order.AddItem(product, item.Quantity);  // regla de negocio en el dominio
        }

        await _orderRepo.AddAsync(order, ct);

        // Un solo SaveChanges para toda la operación:
        // la orden, los items y el descuento de stock se guardan juntos (transacción)
        await _unitOfWork.SaveChangesAsync(ct);

        return new CreateOrderResponse(
            order.Id,
            order.Total.Amount,
            order.Status.ToString()
        );
    }
}
