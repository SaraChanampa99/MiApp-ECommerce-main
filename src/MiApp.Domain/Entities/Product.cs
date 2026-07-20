using MiApp.Domain.Exceptions;
namespace MiApp.Domain.Entities;
public class Product : BaseEntity
{
public string Name { get; private set; } = string.Empty;
public string Description { get; private set; } = string.Empty;
public decimal Price { get; private set; }
public int Stock { get; private set; }
public bool IsActive { get; private set; }
// Constructor privado para EF Core
private Product() { }
// Factory method — única forma de crear un producto válido
public static Product Create(string name, string description, decimal price, int stock)
{
if (string.IsNullOrWhiteSpace(name))
throw new DomainException("El nombre del producto es obligatorio.");
if (price <= 0)
throw new DomainException("El precio debe ser mayor a cero.");
if (stock < 0)
throw new DomainException("El stock no puede ser negativo.");
return new Product
{
Name = name.Trim(),
Description = description?.Trim() ?? string.Empty,
Price = price,
Stock = stock,
IsActive = true
};
}
// Comportamiento del dominio
public void UpdateName(string newName)
{
if (string.IsNullOrWhiteSpace(newName))
throw new DomainException("El nombre del producto es obligatorio.");
Name = newName.Trim();
}

public void UpdateDescription(string newDescription)
{
Description = newDescription?.Trim() ?? string.Empty;
}

public void UpdatePrice(decimal newPrice)
{
if (newPrice <= 0)
throw new DomainException("El precio debe ser mayor a cero.");
Price = newPrice;
}
public void AddStock(int quantity)
{
if (quantity <= 0)
throw new DomainException("La cantidad debe ser mayor a cero.");
Stock += quantity;
}
public void RemoveStock(int quantity)
{
if (quantity <= 0)
throw new DomainException("La cantidad debe ser mayor a cero.");
if (Stock < quantity)
throw new DomainException($"Stock insuficiente. Disponible: {Stock}");
Stock -= quantity;
}
public void Deactivate() => IsActive = false;
public void Activate() => IsActive = true;
}