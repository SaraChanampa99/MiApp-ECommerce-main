using MediatR;
using MiApp.Application.Common.Exceptions;
using MiApp.Domain.Interfaces;
using MiApp.Application.Features.Products.Queries.GetAllProducts;
using MiApp.Domain.Entities;

namespace MiApp.Application.Features.Products.Queries.GetProductById;

public class GetProductByIdQueryHandler
    : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    private readonly IProductRepository _repo;

    public GetProductByIdQueryHandler(IProductRepository repo)
        => _repo = repo;

    public async Task<ProductDto> Handle(
        GetProductByIdQuery query,
        CancellationToken ct)
    {
        var product = await _repo.GetByIdAsync(query.Id, ct)
            ?? throw new NotFoundException(nameof(Product), query.Id);

        return new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.IsActive
        );
    }
}