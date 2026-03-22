// Application/DTOs/MenuRuleDto.cs
using MenuSemanal.Domain.Enums;

namespace MenuSemanal.Application.DTOs;

public record MenuRuleDto(
    Guid Id,
    Guid TenantId,
    string Name,
    MenuRuleType Type,
    bool IsActive,
    string Configuration,
    int Priority,
    DateTime CreatedAt
);

public record MenuRuleViolationDto(
    string RuleName,
    string Message
);

public record MenuValidationResultDto(
    bool IsValid,
    IEnumerable<MenuRuleViolationDto> Violations
);

public record RecipeSuggestionDto(
    Guid RecipeId,
    string RecipeName,
    decimal MatchScore,
    string Reason
);
