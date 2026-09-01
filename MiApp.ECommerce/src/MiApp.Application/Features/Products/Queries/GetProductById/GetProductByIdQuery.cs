using MediatR;
using MiApp.Application.Features.Products.Queries.GetAllProducts;

namespace MiApp.Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;