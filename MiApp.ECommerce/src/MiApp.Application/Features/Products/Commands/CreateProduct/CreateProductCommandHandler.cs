using MediatR;
using MiApp.Domain.Entities;
using MiApp.Domain.Interfaces;

namespace MiApp.Application.Features.Products.Commands.CreateProduct;

public class CreateProductCommandHandler
    : IRequestHandler<CreateProductCommand, CreateProductResponse>
{
    private readonly IProductRepository _repo;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductCommandHandler(IProductRepository repo, IUnitOfWork unitOfWork)
    {
        _repo       = repo;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateProductResponse> Handle(
        CreateProductCommand cmd,
        CancellationToken ct)
    {
        // Usamos el factory method que ya tenés en Product
        var product = Product.Create(cmd.Name, cmd.Description, cmd.Price, cmd.Stock);

        await _repo.AddAsync(product, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new CreateProductResponse(
            product.Id,
            product.Name,
            product.Price,
            product.Stock
        );
    }
}
