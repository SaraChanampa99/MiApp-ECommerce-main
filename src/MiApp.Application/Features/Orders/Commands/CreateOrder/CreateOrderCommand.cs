using MediatR;

namespace MiApp.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderCommand(
    Guid UserId,
    List<OrderItemRequest> Items
) : IRequest<CreateOrderResponse>;

public record OrderItemRequest(Guid ProductId, int Quantity);