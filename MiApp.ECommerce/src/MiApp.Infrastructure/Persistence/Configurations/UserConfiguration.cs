using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiApp.Domain.Entities;
using MiApp.Domain.ValueObjects;

namespace MiApp.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedNever();

        // Value Object Email <-> columna string (conversión de EF Core)
        builder.Property(u => u.Email)
               .HasConversion(e => e.Value, v => Email.Create(v))
               .IsRequired()
               .HasMaxLength(250);

        builder.Property(u => u.Name)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(u => u.PasswordHash).IsRequired();

        builder.Property(u => u.Role)
               .IsRequired()
               .HasMaxLength(20);

        builder.Property(u => u.CreatedAt).IsRequired();

        // Email único en la tabla
        builder.HasIndex(u => u.Email).IsUnique();
    }
}
