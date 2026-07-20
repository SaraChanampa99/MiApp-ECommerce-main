using MediatR;
using MiApp.Application.Common.Exceptions;
using MiApp.Application.Features.Orders.Queries.GetAllOrders;
using MiApp.Domain.Entities;
using MiApp.Domain.Interfaces;

namespace MiApp.Application.Features.Orders.Queries.GetOrderById;

public class GetOrderByIdQueryHandler
    : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    private readonly IOrderRepository _orderRepo;

    public GetOrderByIdQueryHandler(IOrderRepository orderRepo) =>
        _orderRepo = orderRepo;

    public async Task<OrderDto> Handle(
        GetOrderByIdQuery query,
        CancellationToken ct)
    {
        // WithItems: sin el Include los items llegaban vacíos
        var order = await _orderRepo.GetByIdWithItemsAsync(query.Id, ct)
            ?? throw new NotFoundException(nameof(Order), query.Id);

        return new OrderDto(
            order.Id,
            order.UserId,
            order.CreatedAt,
            order.Status.ToString(),
            order.Total.Amount,
            order.Items
                .Select(i => new OrderItemDto(i.ProductId, i.UnitPrice.Amount, i.Quantity))
                .ToList()
        );
    }
}
