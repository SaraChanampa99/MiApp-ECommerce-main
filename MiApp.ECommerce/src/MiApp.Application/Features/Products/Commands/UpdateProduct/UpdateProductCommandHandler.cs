using MediatR;
using MiApp.Application.Common.Exceptions;
using MiApp.Domain.Entities;
using MiApp.Domain.Interfaces;

namespace MiApp.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler
    : IRequestHandler<UpdateProductCommand, UpdateProductResponse>
{
    private readonly IProductRepository _productRepo;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductCommandHandler(IProductRepository productRepo, IUnitOfWork unitOfWork)
    {
        _productRepo = productRepo;
        _unitOfWork  = unitOfWork;
    }

    public async Task<UpdateProductResponse> Handle(
        UpdateProductCommand cmd,
        CancellationToken ct)
    {
        var product = await _productRepo.GetByIdAsync(cmd.Id, ct)
            ?? throw new NotFoundException(nameof(Product), cmd.Id);

        // Actualizar nombre y descripción
        if (!string.IsNullOrWhiteSpace(cmd.Name))
            product.UpdateName(cmd.Name.Trim());

        if (!string.IsNullOrWhiteSpace(cmd.Description))
            product.UpdateDescription(cmd.Description.Trim());

        // Actualizar precio si se proporciona
        if (cmd.Price.HasValue && cmd.Price.Value > 0)
            product.UpdatePrice(cmd.Price.Value);

        // Actualizar stock si se proporciona
        if (cmd.Stock.HasValue)
        {
            var currentStock = product.Stock;
            if (cmd.Stock.Value > currentStock)
                product.AddStock(cmd.Stock.Value - currentStock);
            else if (cmd.Stock.Value < currentStock)
                product.RemoveStock(currentStock - cmd.Stock.Value);
        }

        await _productRepo.UpdateAsync(product, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new UpdateProductResponse(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.IsActive
        );
    }
}
