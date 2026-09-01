using MediatR;

namespace MiApp.Application.Features.Orders.Commands.UpdateOrder;

public record UpdateOrderCommand(
    Guid OrderId,
    string Action  // "Confirm" o "Cancel"
) : IRequest<UpdateOrderResponse>;
