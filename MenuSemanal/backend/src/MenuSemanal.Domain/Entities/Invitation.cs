// Domain/Entities/Invitation.cs

public class Invitation
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Email Email { get; private set; }
    public TenantRole Role { get; private set; }
    public string Token { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public bool IsAccepted { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Constructor privado para EF Core
    private Invitation()
    {
        Email = null!;
        Token = string.Empty;
    }

    public static Invitation Create(Guid id, Guid tenantId, Email email, TenantRole role)
    {
        if (id == Guid.Empty)
            throw new DomainException("Invitation id cannot be empty.");

        if (tenantId == Guid.Empty)
            throw new DomainException("Tenant id cannot be empty.");

        return new Invitation
        {
            Id = id,
            TenantId = tenantId,
            Email = email,
            Role = role,
            Token = Guid.NewGuid().ToString("N"), // Token is securely generated here
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsAccepted = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    public bool IsValid()
    {
        return !IsAccepted && DateTime.UtcNow <= ExpiresAt;
    }

    public void Accept()
    {
        if (!IsValid())
            throw new DomainException("Cannot accept this invitation. It is either expired or already accepted.");

        IsAccepted = true;
    }
}
