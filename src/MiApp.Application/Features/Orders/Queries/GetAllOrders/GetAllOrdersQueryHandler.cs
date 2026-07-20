using MediatR;
using MiApp.Domain.Interfaces;

namespace MiApp.Application.Features.Orders.Queries.GetAllOrders;

public class GetAllOrdersQueryHandler
    : IRequestHandler<GetAllOrdersQuery, List<OrderDto>>
{
    private readonly IOrderRepository _orderRepo;

    public GetAllOrdersQueryHandler(IOrderRepository orderRepo) =>
        _orderRepo = orderRepo;

    public async Task<List<OrderDto>> Handle(
        GetAllOrdersQuery query,
        CancellationToken ct)
    {
        var orders = await _orderRepo.GetAllAsync(ct);

        return orders
            .Select(o => new OrderDto(
                o.Id,
                o.UserId,
                o.CreatedAt,
                o.Status.ToString(),
                o.Total.Amount,
                o.Items
                    .Select(i => new OrderItemDto(i.ProductId, i.UnitPrice.Amount, i.Quantity))
                    .ToList()
            ))
            .ToList();
    }
}
