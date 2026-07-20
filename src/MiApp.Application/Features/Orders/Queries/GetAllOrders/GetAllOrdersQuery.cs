using MediatR;

namespace MiApp.Application.Features.Orders.Queries.GetAllOrders;

public record GetAllOrdersQuery() : IRequest<List<OrderDto>>;
