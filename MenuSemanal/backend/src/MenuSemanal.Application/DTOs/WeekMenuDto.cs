// Application/DTOs/WeekMenuDto.cs
namespace MenuSemanal.Application.DTOs;

public record WeekMenuDto(
    string Id,
    Guid TenantId,
    int Year,
    int WeekNumber,
    string Name,
    bool IsFavorite,
    IEnumerable<MenuDayDto> Days
);
