// Application/DTOs/ShoppingListItemDto.cs
namespace MenuSemanal.Application.DTOs;

public record ShoppingListItemDto(
    Guid Id,
    Guid ShoppingListId,
    string IngredientName,
    decimal Quantity,
    string Unit,
    bool IsPurchased
);
