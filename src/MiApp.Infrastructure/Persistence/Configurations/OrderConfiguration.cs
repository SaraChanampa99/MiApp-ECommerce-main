using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiApp.Domain.Entities;
using MiApp.Domain.ValueObjects;

namespace MiApp.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).ValueGeneratedNever();

        builder.Property(o => o.UserId).IsRequired();
        builder.Property(o => o.CreatedAt).IsRequired();

        // Value Object Money <-> columna decimal (siempre ARS en este sistema)
        builder.Property(o => o.Total)
               .HasConversion(m => m.Amount, v => Money.Create(v, "ARS"))
               .IsRequired()
               .HasColumnType("decimal(18,2)");

        // Enum guardado como string legible, no como número
        builder.Property(o => o.Status)
               .HasConversion<string>()
               .HasMaxLength(20);

        // Relación 1:N con OrderItems — cascade delete
        builder.HasMany(o => o.Items)
               .WithOne()
               .HasForeignKey(i => i.OrderId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
