using MediatR;

namespace MiApp.Application.Features.Products.Commands.UpdateProduct;

public record UpdateProductCommand(
    Guid Id,
    string Name,
    string Description,
    decimal? Price,
    int? Stock
) : IRequest<UpdateProductResponse>;
