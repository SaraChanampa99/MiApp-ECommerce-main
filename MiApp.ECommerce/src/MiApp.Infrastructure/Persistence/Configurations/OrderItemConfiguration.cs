using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiApp.Domain.Entities;
using MiApp.Domain.ValueObjects;

namespace MiApp.Infrastructure.Persistence.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");

        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedNever();

        // Value Object Money <-> columna decimal
        builder.Property(i => i.UnitPrice)
               .HasConversion(m => m.Amount, v => Money.Create(v, "ARS"))
               .HasColumnType("decimal(18,2)")
               .IsRequired();

        builder.Property(i => i.Quantity).IsRequired();
        builder.Property(i => i.ProductId).IsRequired();
        builder.Property(i => i.OrderId).IsRequired();

        // Subtotal es calculado en C# — NO se persiste en BD
        builder.Ignore(i => i.Subtotal);
    }
}
