// Domain/Entities/MenuRule.cs
using System.Text.Json;
using MenuSemanal.Domain.Enums;

public class MenuRule
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public string Name { get; private set; }
    public MenuRuleType Type { get; private set; }
    public bool IsActive { get; private set; }
    public string Configuration { get; private set; } // JSON serialized configuration
    public int Priority { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Constructor privado para EF Core
    private MenuRule()
    {
        Name = string.Empty;
        Configuration = string.Empty;
    }

    public static MenuRule Create(
        Guid id, 
        Guid tenantId, 
        string name, 
        MenuRuleType type, 
        string configuration, 
        int priority)
    {
        if (id == Guid.Empty)
            throw new DomainException("MenuRule id cannot be empty.");

        if (tenantId == Guid.Empty)
            throw new DomainException("Tenant id cannot be empty.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Rule name cannot be empty.");

        if (!Enum.IsDefined(typeof(MenuRuleType), type))
            throw new DomainException("Invalid rule type.");

        ValidateConfiguration(type, configuration);

        return new MenuRule
        {
            Id = id,
            TenantId = tenantId,
            Name = name.Trim(),
            Type = type,
            IsActive = true,
            Configuration = configuration,
            Priority = priority,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void UpdateConfiguration(string configuration)
    {
        ValidateConfiguration(Type, configuration);
        Configuration = configuration;
    }

    public void UpdatePriority(int priority)
    {
        Priority = priority;
    }

    private static void ValidateConfiguration(MenuRuleType type, string jsonConfig)
    {
        if (string.IsNullOrWhiteSpace(jsonConfig))
            throw new DomainException("Configuration cannot be empty.");

        try
        {
            using var doc = JsonDocument.Parse(jsonConfig);
            // Full JSON validation could reside in domain services, but ensuring it parses is minimum.
            // Domain specific shape based on type could be added here.
        }
        catch (JsonException)
        {
            throw new DomainException("Configuration must be valid JSON.");
        }
    }
}
