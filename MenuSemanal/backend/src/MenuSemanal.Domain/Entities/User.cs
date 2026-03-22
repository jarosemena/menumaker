// Domain/Entities/User.cs
public class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Email Email { get; private set; }
    public string? PhotoUrl { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Constructor privado: nadie puede hacer new User() desde fuera
    private User()
    {
        // Provide safe defaults to satisfy the compiler's non-nullable checks.
        // The factory method Create(...) will overwrite these values for real instances.
        Name = string.Empty;
        Email = null!;
        PhotoUrl = null;
    }

    // Factory method: único punto de creación válido
    public static User Create(Guid id, string name, Email email)
    {
        if (id == Guid.Empty)
            throw new DomainException("User id cannot be empty.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("User name cannot be empty.");

        if (name.Length > 100)
            throw new DomainException("User name cannot exceed 100 characters.");

        return new User
        {
            Id = id,
            Name = name.Trim(),
            Email = email,
            PhotoUrl = null,
            CreatedAt = DateTime.UtcNow
        };
    }

    // Comportamiento de dominio: gestión del perfil
    public void UpdateProfile(string name, string? photoUrl)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("User name cannot be empty.");

        if (name.Length > 100)
            throw new DomainException("User name cannot exceed 100 characters.");

        if (photoUrl is not null && photoUrl.Length > 500)
            throw new DomainException("Photo URL cannot exceed 500 characters.");

        Name = name.Trim();
        PhotoUrl = photoUrl;
        UpdatedAt = DateTime.UtcNow;
    }
}