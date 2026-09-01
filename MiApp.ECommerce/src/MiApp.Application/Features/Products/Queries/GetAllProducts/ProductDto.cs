namespace MiApp.Application.Features.Products.Queries.GetAllProducts;

public record ProductDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    bool IsActive
);  