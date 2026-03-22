// Application/DTOs/NotificationDataDto.cs

namespace MenuSemanal.Application.DTOs;

public record MenuNotificationData(
    string WeekMenuId,
    string WeekMenuName,
    IEnumerable<string> PendingDays
);

public record ShoppingListNotificationData(
    Guid ShoppingListId,
    string WeekMenuName,
    int ItemsCount,
    int PendingPurchasesCount
);
