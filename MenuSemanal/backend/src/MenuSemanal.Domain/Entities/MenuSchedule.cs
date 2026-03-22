// Domain/Entities/MenuSchedule.cs

public class MenuSchedule
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public DayOfWeek ExecutionDay { get; private set; }
    public int WeeksToCreate { get; private set; }
    public string TemplateWeekMenuId { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Constructor privado para EF Core
    private MenuSchedule()
    {
        TemplateWeekMenuId = string.Empty;
    }

    public static MenuSchedule Create(Guid id, Guid tenantId, DayOfWeek executionDay, int weeksToCreate, string templateWeekMenuId)
    {
        if (id == Guid.Empty)
            throw new DomainException("MenuSchedule id cannot be empty.");

        if (tenantId == Guid.Empty)
            throw new DomainException("Tenant id cannot be empty.");

        if (weeksToCreate < 1 || weeksToCreate > 2) // Requerimiento: 1 o 2 semanas siguientes
            throw new DomainException("Weeks to create must be 1 or 2.");

        if (string.IsNullOrWhiteSpace(templateWeekMenuId))
            throw new DomainException("TemplateWeekMenuId cannot be empty.");

        if (!Enum.IsDefined(typeof(DayOfWeek), executionDay))
            throw new DomainException("Execution day must be a valid day of week.");

        return new MenuSchedule
        {
            Id = id,
            TenantId = tenantId,
            ExecutionDay = executionDay,
            WeeksToCreate = weeksToCreate,
            TemplateWeekMenuId = templateWeekMenuId,
            IsActive = true, // By default active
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

    public void Update(DayOfWeek executionDay, int weeksToCreate, string templateWeekMenuId)
    {
        if (weeksToCreate < 1 || weeksToCreate > 2)
            throw new DomainException("Weeks to create must be 1 or 2.");

        if (string.IsNullOrWhiteSpace(templateWeekMenuId))
            throw new DomainException("TemplateWeekMenuId cannot be empty.");

        if (!Enum.IsDefined(typeof(DayOfWeek), executionDay))
            throw new DomainException("Execution day must be a valid day of week.");

        ExecutionDay = executionDay;
        WeeksToCreate = weeksToCreate;
        TemplateWeekMenuId = templateWeekMenuId;
        UpdatedAt = DateTime.UtcNow;
    }
}
