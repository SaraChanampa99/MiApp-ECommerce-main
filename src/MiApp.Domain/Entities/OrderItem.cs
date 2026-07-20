using MiApp.Domain.ValueObjects;

namespace MiApp.Domain.Entities;

public class OrderItem : BaseEntity
{
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public Money UnitPrice { get; private set; } = null!;  // Value Object
    public int Quantity { get; private set; }
    public Money Subtotal => UnitPrice.Multiply(Quantity);  // calculado, no se persiste en BD

    private OrderItem() { }  // para EF Core

    public OrderItem(Guid orderId, Guid productId, Money unitPrice, int quantity) : base()
    {
        OrderId   = orderId;
        ProductId = productId;
        UnitPrice = unitPrice;
        Quantity  = quantity;
    }
}
