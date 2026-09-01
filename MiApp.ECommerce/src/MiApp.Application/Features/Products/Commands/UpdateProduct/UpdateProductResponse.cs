namespace MiApp.Application.Features.Products.Commands.UpdateProduct;

public record UpdateProductResponse(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    bool IsActive
);
