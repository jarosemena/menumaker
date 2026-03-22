// Domain/Entities/NotificationConfig.cs
using MenuSemanal.Domain.Enums;

public class NotificationConfig
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid TenantId { get; private set; }
    public NotificationType Type { get; private set; }
    public DayOfWeek DayOfWeek { get; private set; }
    public TimeSpan TimeOfDay { get; private set; }
    public NotificationChannel Channels { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Constructor privado para EF Core
    private NotificationConfig()
    {
    }

    public static NotificationConfig Create(
        Guid id, 
        Guid userId, 
        Guid tenantId, 
        NotificationType type, 
        DayOfWeek dayOfWeek, 
        TimeSpan timeOfDay, 
        NotificationChannel channels)
    {
        if (id == Guid.Empty)
            throw new DomainException("NotificationConfig id cannot be empty.");

        if (userId == Guid.Empty)
            throw new DomainException("UserId cannot be empty.");

        if (tenantId == Guid.Empty)
            throw new DomainException("TenantId cannot be empty.");

        if (!Enum.IsDefined(typeof(NotificationType), type))
            throw new DomainException("Invalid notification type.");

        if (!Enum.IsDefined(typeof(DayOfWeek), dayOfWeek))
            throw new DomainException("Invalid day of week.");

        if (timeOfDay < TimeSpan.Zero || timeOfDay >= TimeSpan.FromDays(1))
            throw new DomainException("Time of day must be a valid 24h format.");

        if (channels == NotificationChannel.None)
            throw new DomainException("At least one notification channel must be selected.");

        return new NotificationConfig
        {
            Id = id,
            UserId = userId,
            TenantId = tenantId,
            Type = type,
            DayOfWeek = dayOfWeek,
            TimeOfDay = timeOfDay,
            Channels = channels,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(DayOfWeek dayOfWeek, TimeSpan timeOfDay, NotificationChannel channels)
    {
        if (!Enum.IsDefined(typeof(DayOfWeek), dayOfWeek))
            throw new DomainException("Invalid day of week.");

        if (timeOfDay < TimeSpan.Zero || timeOfDay >= TimeSpan.FromDays(1))
            throw new DomainException("Time of day must be a valid 24h format.");

        if (channels == NotificationChannel.None)
            throw new DomainException("At least one notification channel must be selected.");

        DayOfWeek = dayOfWeek;
        TimeOfDay = timeOfDay;
        Channels = channels;
        UpdatedAt = DateTime.UtcNow;
    }
}
