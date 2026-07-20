namespace MiApp.Application.Features.Orders.Commands.UpdateOrder;

public record UpdateOrderResponse(
    Guid OrderId,
    string Status,
    string Message
);
