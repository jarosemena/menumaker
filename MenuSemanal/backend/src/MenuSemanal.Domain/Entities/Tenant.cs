// Domain/Entities/Tenant.cs
using System.Text.RegularExpressions;
using MenuSemanal.Domain.Enums;

public class Tenant
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Slug Slug { get; private set; }
    public string? CustomDomain { get; private set; }
    public TenantPlan Plan { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Constructor privado para EF Core / restricciones
    private Tenant()
    {
        Name = string.Empty;
        Slug = null!;
    }

    // Factory method
    public static Tenant Create(Guid id, string name, Slug slug, TenantPlan plan = TenantPlan.Free)
    {
        if (id == Guid.Empty)
            throw new DomainException("Tenant id cannot be empty.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Tenant name cannot be empty.");
            
        if (name.Length > 100)
            throw new DomainException("Tenant name cannot exceed 100 characters.");

        return new Tenant
        {
            Id = id,
            Name = name.Trim(),
            Slug = slug,
            Plan = plan,
            CustomDomain = null,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Tenant name cannot be empty.");
            
        if (name.Length > 100)
            throw new DomainException("Tenant name cannot exceed 100 characters.");

        Name = name.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetCustomDomain(string? customDomain)
    {
        if (!string.IsNullOrWhiteSpace(customDomain))
        {
            if (customDomain.Length > 253)
                throw new DomainException("Custom domain cannot exceed 253 characters.");

            // Simple domain validation regex
            if (!Regex.IsMatch(customDomain, @"^([a-zA-Z0-9]([a-zA-Z0-9\-]{0,61}[a-zA-Z0-9])?\.)+[a-zA-Z]{2,}$"))
                throw new DomainException($"'{customDomain}' is not a valid domain format.");
        }

        CustomDomain = customDomain?.Trim().ToLowerInvariant();
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpgradePlan(TenantPlan newPlan)
    {
        Plan = newPlan;
        UpdatedAt = DateTime.UtcNow;
    }
}
