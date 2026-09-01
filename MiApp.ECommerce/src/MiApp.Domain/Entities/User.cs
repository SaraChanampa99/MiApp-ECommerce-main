using MiApp.Domain.Exceptions;
using MiApp.Domain.ValueObjects;

namespace MiApp.Domain.Entities;

public class User : BaseEntity
{
    // Value Object: garantiza que nunca exista un User con email inválido
    public Email Email { get; private set; } = null!;
    public string Name { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string Role { get; private set; } = "User";  // "User" | "Admin"
    public DateTime CreatedAt { get; private set; }

    private User() { }  // para EF Core

    public User(string email, string name, string passwordHash) : base()
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("El hash de contraseña es obligatorio.");

        Email        = Email.Create(email);  // la validación vive en el Value Object
        Name         = name.Trim();
        PasswordHash = passwordHash;
        CreatedAt    = DateTime.UtcNow;
    }

    public void MakeAdmin() => Role = "Admin";
    public void MakeUser()  => Role = "User";
}
