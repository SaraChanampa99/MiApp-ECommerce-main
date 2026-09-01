using MediatR;
using MiApp.Application.Features.Orders.Queries.GetAllOrders;

namespace MiApp.Application.Features.Orders.Queries.GetOrderById;

public record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto>;
