namespace MiApp.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderResponse(Guid OrderId, decimal Total, string Status, string Message);