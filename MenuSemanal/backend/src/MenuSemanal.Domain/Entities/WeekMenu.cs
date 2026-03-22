// Domain/Entities/WeekMenu.cs
using MenuSemanal.Domain.Enums;

public class WeekMenu
{
    private readonly List<MenuDay> _days = new();

    public string Id { get; private set; } // Format: YYYY-WW
    public Guid TenantId { get; private set; }
    public int Year { get; private set; }
    public int WeekNumber { get; private set; }
    public string Name { get; private set; }
    public bool IsFavorite { get; private set; }
    
    public IReadOnlyCollection<MenuDay> Days => _days.AsReadOnly();

    // Constructor privado para EF Core
    private WeekMenu()
    {
        Id = string.Empty;
        Name = string.Empty;
    }

    public static WeekMenu Create(Guid tenantId, int year, int weekNumber, string name)
    {
        if (tenantId == Guid.Empty)
            throw new DomainException("TenantId cannot be empty.");

        if (year < 2000 || year > 2100)
            throw new DomainException("Year must be between 2000 and 2100.");

        if (weekNumber < 1 || weekNumber > 53)
            throw new DomainException("Week number must be between 1 and 53.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Menu name cannot be empty.");

        if (name.Length > 100)
            throw new DomainException("Menu name cannot exceed 100 characters.");

        return new WeekMenu
        {
            Id = GenerateId(year, weekNumber),
            TenantId = tenantId,
            Year = year,
            WeekNumber = weekNumber,
            Name = name.Trim(),
            IsFavorite = false
        };
    }

    public static string GenerateId(int year, int weekNumber)
    {
        return $"{year}-{weekNumber:D2}";
    }

    public void Update(string name, int year, int weekNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Menu name cannot be empty.");

        if (year < 2000 || year > 2100)
            throw new DomainException("Year must be between 2000 and 2100.");

        if (weekNumber < 1 || weekNumber > 53)
            throw new DomainException("Week number must be between 1 and 53.");

        Name = name.Trim();
        Year = year;
        WeekNumber = weekNumber;
        
        // Changing year/week technically changes the logical identity, but the Id string might remain the same 
        // depending on EF Core configurations. Often it's better to create a new one, 
        // but we'll fulfill the requirement of Update method. 
        // The requirement says "Add Update" method.
    }

    public void ToggleFavorite()
    {
        IsFavorite = !IsFavorite;
    }

    public void AssignRecipe(Guid menuDayId, DayOfWeek dayOfWeek, MealType mealType, Guid recipeId)
    {
        // Remove existing assignment for that day/meal if any
        RemoveRecipe(dayOfWeek, mealType);

        var menuDay = new MenuDay(menuDayId, Id, dayOfWeek, mealType, recipeId);
        _days.Add(menuDay);
    }

    public void RemoveRecipe(DayOfWeek dayOfWeek, MealType mealType)
    {
        var existing = _days.FirstOrDefault(d => d.DayOfWeek == dayOfWeek && d.MealType == mealType);
        if (existing is not null)
        {
            _days.Remove(existing);
        }
    }

    // Validation method to ensure the menu meets criteria
    public void ValidateCompletion()
    {
        var daysWithLessMeals = Enum.GetValues<DayOfWeek>()
            .Select(d => new 
            { 
                Day = d, 
                Count = _days.Count(md => md.DayOfWeek == d && 
                    (md.MealType == MealType.Breakfast || 
                     md.MealType == MealType.Lunch || 
                     md.MealType == MealType.Dinner)) 
            })
            .Where(x => x.Count < 3)
            .ToList();

        if (daysWithLessMeals.Any())
        {
            var formattedDays = string.Join(", ", daysWithLessMeals.Select(d => d.Day.ToString()));
            throw new DomainException($"The following days have less than 3 core meals (Breakfast, Lunch, Dinner): {formattedDays}");
        }
    }
}
