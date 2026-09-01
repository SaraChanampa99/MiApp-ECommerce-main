using MiApp.Domain.Enums;
using MiApp.Domain.Exceptions;
using MiApp.Domain.ValueObjects;

namespace MiApp.Domain.Entities;

public class Order : BaseEntity
{
    public Guid UserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public OrderStatus Status { get; private set; }
    public Money Total { get; private set; } = null!;  // Value Object

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { }  // para EF Core

    public Order(Guid userId) : base()
    {
        if (userId == Guid.Empty)
            throw new DomainException("El UserId es obligatorio.");

        UserId    = userId;
        CreatedAt = DateTime.UtcNow;
        Status    = OrderStatus.Pending;
        Total     = Money.Zero();
    }

    public void AddItem(Product product, int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("La cantidad debe ser mayor a cero.");

        product.RemoveStock(quantity);  // la regla de negocio vive en Product

        var item = new OrderItem(Id, product.Id, Money.Create(product.Price), quantity);
        _items.Add(item);
        Total = Total.Add(item.Subtotal);  // suma con Value Object (valida moneda)
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException("Solo se pueden confirmar órdenes en estado Pending.");
        if (!_items.Any())
            throw new DomainException("La orden debe tener al menos un ítem.");

        Status = OrderStatus.Confirmed;
    }

    // Resultado del PaymentService: la transición de estados vive en el dominio
    public void MarkAsPaid()
    {
        if (Status != OrderStatus.Confirmed)
            throw new DomainException("Solo se puede pagar una orden confirmada.");

        Status = OrderStatus.Paid;
    }

    public void RejectPayment()
    {
        if (Status != OrderStatus.Confirmed)
            throw new DomainException("Solo se puede rechazar el pago de una orden confirmada.");

        Status = OrderStatus.PaymentRejected;
    }

    public void Cancel()
    {
        if (Status is OrderStatus.Shipped or OrderStatus.Delivered)
            throw new DomainException("No se puede cancelar una orden ya enviada o entregada.");

        Status = OrderStatus.Cancelled;
    }
}
