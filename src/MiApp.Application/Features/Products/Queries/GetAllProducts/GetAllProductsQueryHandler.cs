using MediatR;
using MiApp.Domain.Interfaces;

namespace MiApp.Application.Features.Products.Queries.GetAllProducts;

public class GetAllProductsQueryHandler
    : IRequestHandler<GetAllProductsQuery, List<ProductDto>>
{
    private readonly IProductRepository _repo;

    public GetAllProductsQueryHandler(IProductRepository repo)
        => _repo = repo;

    public async Task<List<ProductDto>> Handle(
        GetAllProductsQuery query,
        CancellationToken ct)
    {
        var products = await _repo.GetActiveProductsAsync(ct);

        return products.Select(p => new ProductDto(
            p.Id,
            p.Name,
            p.Description,
            p.Price,
            p.Stock,
            p.IsActive
        )).ToList();
    }
}