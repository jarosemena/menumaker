// Application/DTOs/ShoppingListDto.cs
namespace MenuSemanal.Application.DTOs;

public record ShoppingListDto(
    Guid Id,
    string WeekMenuId,
    Guid TenantId,
    IEnumerable<ShoppingListItemDto> Items
);
