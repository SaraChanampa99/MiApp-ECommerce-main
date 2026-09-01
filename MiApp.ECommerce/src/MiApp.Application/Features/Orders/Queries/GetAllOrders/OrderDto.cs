namespace MiApp.Application.Features.Orders.Queries.GetAllOrders;

public record OrderDto(
    Guid Id,
    Guid UserId,
    DateTime CreatedAt,
    string Status,
    decimal Total,
    List<OrderItemDto> Items
);

public record OrderItemDto(
    Guid ProductId,
    decimal Price,
    int Quantity
);
