# Documento de Diseño Técnico

## Overview

### Propósito del Sistema

Sistema web multi-tenant para gestión de menús semanales en hogares que permite a usuarios crear recetas, planificar menús, generar listas de compras automáticas, programar creación de menús, obtener sugerencias basadas en ingredientes disponibles, buscar nuevas recetas con IA, y recibir notificaciones. Cada hogar opera como tenant independiente con aislamiento estricto de datos mediante Row Level Security (RLS) y validación en múltiples capas.

### Arquitectura General

El sistema implementa una arquitectura de tres capas con separación clara de responsabilidades:

**Backend (.NET 8+)**: API REST con arquitectura hexagonal
- Domain: Entidades, value objects, interfaces de repositorio
- Application: Casos de uso, DTOs, interfaces de servicios externos
- Infrastructure: Implementaciones de repositorios (EF Core), servicios de IA (Groq), storage (Supabase), autenticación (JWT)
- WebAPI: Controladores, middleware de tenant, filtros de autorización

**Frontend (Next.js 14+ con App Router)**: Aplicación web con TypeScript
- Tailwind CSS para estilos
- React Hook Form + Zod para validación de formularios
- Componentes reutilizables con shadcn/ui
- Gestión de estado para tenant activo
- Server Components y Client Components según necesidad

**Base de Datos (Supabase - PostgreSQL)**: Almacenamiento con RLS
- Todas las tablas de negocio incluyen tenant_id
- Políticas RLS para aislamiento automático
- Supabase Auth para autenticación
- Supabase Storage para imágenes con estructura tenants/{tenant_id}/

**Servicios Externos**:
- Groq API: Generación de recetas con IA basada en criterios específicos
- Servicio de Email: Notificaciones por correo electrónico
- Web Push: Notificaciones push al navegador


### Diagrama de Arquitectura de Componentes

```mermaid
graph TB
    subgraph "Cliente"
        Browser[Navegador Web]
    end
    
    subgraph "Frontend - Vercel"
        NextJS[Next.js App Router]
        Components[Componentes React]
        State[Estado Global]
    end
    
    subgraph "Backend - Google Cloud"
        API[WebAPI Layer]
        Middleware[Tenant Middleware]
        Auth[Auth Middleware]
        Application[Application Layer]
        Domain[Domain Layer]
        Infrastructure[Infrastructure Layer]
        Scheduler[Scheduler Service]
    end
    
    subgraph "Servicios Externos"
        Supabase[(Supabase PostgreSQL)]
        SupabaseAuth[Supabase Auth]
        SupabaseStorage[Supabase Storage]
        Groq[Groq API]
        Email[Email Service]
        Push[Web Push Service]
    end
    
    Browser --> NextJS
    NextJS --> Components
    Components --> State
    NextJS --> API
    
    API --> Middleware
    Middleware --> Auth
    Auth --> Application
    Application --> Domain
    Application --> Infrastructure
    
    Infrastructure --> Supabase
    Infrastructure --> SupabaseAuth
    Infrastructure --> SupabaseStorage
    Infrastructure --> Groq
    Infrastructure --> Email
    Infrastructure --> Push
    
    Scheduler --> Application
    Scheduler --> Infrastructure
```


### Flujo Multi-Tenant

```mermaid
sequenceDiagram
    participant U as Usuario
    participant F as Frontend
    participant M as Tenant Middleware
    participant A as Auth Middleware
    participant App as Application Layer
    participant DB as Supabase (RLS)
    
    U->>F: Accede a /{tenant-slug}/recipes
    F->>M: GET /api/{tenant-slug}/recipes
    M->>M: Extrae tenant_id desde slug
    M->>A: Valida JWT token
    A->>A: Extrae user_id del token
    A->>DB: Verifica user_tenants(user_id, tenant_id)
    DB-->>A: Acceso permitido
    A->>App: Ejecuta caso de uso con tenant_id
    App->>DB: SELECT * FROM recipes WHERE tenant_id = ?
    Note over DB: RLS aplica filtro automático
    DB-->>App: Recetas del tenant
    App-->>F: Respuesta JSON
    F-->>U: Muestra recetas
```


## Architecture

### Arquitectura Hexagonal del Backend

El backend implementa arquitectura hexagonal (puertos y adaptadores) para mantener el dominio independiente de detalles de infraestructura:

**Domain Layer (Núcleo)**:
- Entidades: Tenant, User, Recipe, RecipeIngredient, Menu, MenuDay, ShoppingList, ShoppingListItem, Invitation, MenuSchedule, NotificationConfig
- Value Objects: Email, Slug, TenantRole, NotificationChannel, DayOfWeek
- Interfaces de Repositorio: ITenantRepository, IRecipeRepository, IMenuRepository, etc.
- Reglas de negocio y validaciones de dominio

**Application Layer (Casos de Uso)**:
- Comandos: CreateRecipeCommand, UpdateMenuCommand, GenerateShoppingListCommand
- Queries: GetRecipesQuery, GetMenuByIdQuery, GetTenantsForUserQuery
- Handlers: Implementan lógica de casos de uso
- DTOs: RecipeDto, MenuDto, ShoppingListDto
- Interfaces de servicios externos: IAIRecipeService, IEmailService, IStorageService

**Infrastructure Layer (Adaptadores)**:
- Repositorios con EF Core: RecipeRepository, MenuRepository, TenantRepository
- Servicios externos: GroqAIService, SupabaseStorageService, EmailService
- Configuración de base de datos y migraciones
- Implementación de servicios de notificaciones

**WebAPI Layer (Presentación)**:
- Controladores REST: RecipesController, MenusController, TenantsController
- Middleware: TenantExtractionMiddleware, ExceptionHandlingMiddleware
- Filtros: AuthorizationFilter, TenantValidationFilter
- Configuración de Swagger/OpenAPI

### Capas del Frontend

**Presentation Layer**:
- Pages (App Router): app/[tenant]/recipes, app/[tenant]/menus, app/[tenant]/shopping-lists
- Layouts: RootLayout, TenantLayout con selector de hogar
- Loading y Error boundaries

**Component Layer**:
- UI Components: Button, Input, Card, Dialog (shadcn/ui)
- Feature Components: RecipeForm, MenuPlanner, ShoppingListEditor
- Layout Components: Header, Sidebar, TenantSelector

**State Management**:
- Server State: React Query para datos del backend
- Client State: Zustand para tenant activo y UI state
- Form State: React Hook Form

**API Layer**:
- API Client con fetch wrapper
- Interceptores para agregar JWT token
- Manejo de errores centralizado


### Estrategia Multi-Tenant

**Identificación de Tenant**:
1. URL con slug: `/{tenant-slug}/recipes`
2. Dominio personalizado (plan premium): `custom-domain.com/recipes`
3. Middleware extrae tenant_id desde slug o dominio
4. tenant_id se propaga a través de todo el request

**Aislamiento de Datos (Defensa en Profundidad)**:

Capa 1 - Middleware:
- Extrae tenant_id de la URL
- Valida que el usuario tiene acceso al tenant
- Inyecta tenant_id en el contexto del request

Capa 2 - Application Layer:
- Todos los casos de uso reciben tenant_id
- Valida que los recursos pertenecen al tenant
- Filtra queries por tenant_id

Capa 3 - Database (RLS):
- Políticas RLS en todas las tablas con tenant_id
- Filtrado automático en SELECT
- Validación automática en INSERT/UPDATE/DELETE
- Previene fugas incluso si hay bugs en el código

Capa 4 - Storage:
- Estructura de carpetas: tenants/{tenant_id}/recipes/{file}
- Políticas RLS en storage
- Validación de ruta en cada operación

**Gestión de Roles**:
- owner: Acceso completo, gestión de miembros, configuración de tenant
- member: Crear/editar/eliminar recetas y menús, generar listas de compras
- viewer: Solo lectura de recetas y menús


## Components and Interfaces

### Backend Components

#### Domain Entities

**Tenant**
```csharp
public class Tenant
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Slug Slug { get; private set; }
    public string? CustomDomain { get; private set; }
    public TenantPlan Plan { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    public void UpdateName(string name);
    public void SetCustomDomain(string domain);
    public void UpgradePlan(TenantPlan plan);
}
```

**User**
```csharp
public class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Email Email { get; private set; }
    public string? PhotoUrl { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    public void UpdateProfile(string name, string? photoUrl);
}
```

**Recipe**
```csharp
public class Recipe
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public string Instructions { get; private set; }
    public int Servings { get; private set; }
    public MealType MealTypes { get; private set; } // Flags enum
    public string? PhotoUrl { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public List<RecipeIngredient> Ingredients { get; private set; }
    
    public void Update(string name, string? description, string instructions, int servings, MealType mealTypes);
    public void AddIngredient(string name, decimal quantity, string unit);
    public void RemoveIngredient(Guid ingredientId);
    public void UpdatePhoto(string photoUrl);
}

[Flags]
public enum MealType
{
    None = 0,
    Breakfast = 1,
    Lunch = 2,
    Dinner = 4,
    All = Breakfast | Lunch | Dinner
}
```

**RecipeIngredient**
```csharp
public class RecipeIngredient
{
    public Guid Id { get; private set; }
    public Guid RecipeId { get; private set; }
    public string Name { get; private set; }
    public decimal Quantity { get; private set; }
    public string Unit { get; private set; }
    
    public void Update(string name, decimal quantity, string unit);
}
```

**WeekMenu**
```csharp
public class WeekMenu
{
    public string Id { get; private set; } // Formato "YYYY-WW" (ej: "2026-02")
    public Guid TenantId { get; private set; }
    public int Year { get; private set; }
    public int WeekNumber { get; private set; } // 1-53
    public string Name { get; private set; }
    public bool IsFavorite { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public List<MenuDay> Days { get; private set; }
    
    public void Update(string name, int year, int weekNumber);
    public void ToggleFavorite();
    public void AssignRecipe(DayOfWeek day, MealType mealType, Guid recipeId);
    public void RemoveRecipe(DayOfWeek day, MealType mealType);
    public static string GenerateId(int year, int weekNumber) => $"{year}-{weekNumber:D2}";
}
```

**MenuDay**
```csharp
public class MenuDay
{
    public Guid Id { get; private set; }
    public string WeekMenuId { get; private set; }
    public DayOfWeek DayOfWeek { get; private set; }
    public MealType MealType { get; private set; }
    public Guid RecipeId { get; private set; }
}

public enum MealType
{
    Breakfast = 1,
    Lunch = 2,
    Dinner = 3
}
**ShoppingList**
```csharp
public class ShoppingList
{
    public Guid Id { get; private set; }
    public string WeekMenuId { get; private set; }
    public Guid TenantId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public List<ShoppingListItem> Items { get; private set; }
    
    public void AddItem(string ingredientName, decimal quantity, string unit);
    public void MarkItemAsPurchased(Guid itemId);
    public void UpdateItemQuantity(Guid itemId, decimal quantity);
    public void RemoveItem(Guid itemId);
}
``` public void RemoveItem(Guid itemId);
}
```
    public Guid Id { get; private set; }
    public Guid ShoppingListId { get; private set; }
    public string IngredientName { get; private set; }
    public decimal Quantity { get; private set; }
    public string Unit { get; private set; }
    public bool IsPurchased { get; private set; }
    
    public void MarkAsPurchased();
    public void Unmark();
    public void UpdateQuantity(decimal quantity);
}
```

**Invitation**
```csharp
public class Invitation
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public string Email { get; private set; }
    public TenantRole Role { get; private set; }
    public string Token { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public bool IsAccepted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    public bool IsValid();
    public void Accept();
}
```

**MenuSchedule**
```csharp
public class MenuSchedule
**MenuSchedule**
```csharp
public class MenuSchedule
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public DayOfWeek ExecutionDay { get; private set; }
    public int WeeksToCreate { get; private set; } // 1 o 2
    public string TemplateWeekMenuId { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    public void Activate();
    public void Deactivate();
    public void Update(DayOfWeek executionDay, int weeksToCreate, string templateWeekMenuId);
}
``` public void Update(DayOfWeek executionDay, int weeksToCreate, string templateWeekMenuId);
}
**NotificationConfig**
```csharp
public class NotificationConfig
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid TenantId { get; private set; }
    public NotificationType Type { get; private set; } // Menu, ShoppingList
    public DayOfWeek DayOfWeek { get; private set; }
    public TimeSpan TimeOfDay { get; private set; }
    public NotificationChannel Channels { get; private set; } // Email, Push (flags)
    public bool IsActive { get; private set; }
    
    public void Activate();
    public void Deactivate();
    public void Update(DayOfWeek day, TimeSpan time, NotificationChannel channels);
}
```

**MenuRule**
```csharp
public class MenuRule
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public string Name { get; private set; }
    public MenuRuleType Type { get; private set; }
    public bool IsActive { get; private set; }
    public string Configuration { get; private set; } // JSON con configuración específica
    public int Priority { get; private set; } // Orden de aplicación
    public DateTime CreatedAt { get; private set; }
    
    public void Activate();
    public void Deactivate();
    public void UpdateConfiguration(string configuration);
    public void UpdatePriority(int priority);
}

public enum MenuRuleType
{
    // Restricciones de repetición
    NoRepeatRecipeInWeek,           // No repetir receta en la misma semana
    NoRepeatRecipeFromPreviousWeek, // No repetir recetas de la semana anterior
    NoRepeatRecipeInDays,           // No repetir receta en X días consecutivos
    
    // Reglas de copia/duplicación
    CopyMealBetweenDays,            // Copiar comida entre días específicos
    RepeatMealPattern,              // Repetir patrón de comidas
    
    // Días libres
    FreeDayRule,                    // Día completamente libre (sin comidas)
    FreeMealRule,                   // Comida específica libre en día específico
    
    // Restricciones de tipo de comida
    RequiredMealType,               // Tipo de comida obligatorio en día específico
    ForbiddenMealType,              // Tipo de comida prohibido en día específico
    
    // Variedad
    MinimumVariety,                 // Mínimo de recetas diferentes en la semana
    MaximumRepetitions              // Máximo de veces que puede repetirse una receta
}
```# Repository Interfaces

```csharp
#### Repository Interfaces

```csharp
public interface ITenantRepository
{
    Task<Tenant?> GetByIdAsync(Guid id);
    Task<Tenant?> GetBySlugAsync(string slug);
    Task<Tenant?> GetByCustomDomainAsync(string domain);
    Task<List<Tenant>> GetTenantsForUserAsync(Guid userId);
    Task<bool> SlugExistsAsync(string slug);
    Task AddAsync(Tenant tenant);
    Task UpdateAsync(Tenant tenant);
}

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByEmailAsync(string email);
    Task AddAsync(User user);
    Task UpdateAsync(User user);
}

public interface IRecipeRepository
{
    Task<Recipe?> GetByIdAsync(Guid id, Guid tenantId);
    Task<List<Recipe>> GetAllAsync(Guid tenantId, int page, int pageSize);
    Task<List<Recipe>> SearchByNameAsync(Guid tenantId, string searchTerm);
    Task<List<Recipe>> GetByIngredientsAsync(Guid tenantId, List<string> ingredients);
    Task<List<Recipe>> GetByMealTypeAsync(Guid tenantId, MealType mealType);
    Task AddAsync(Recipe recipe);
    Task UpdateAsync(Recipe recipe);
    Task DeleteAsync(Guid id, Guid tenantId);
}

public interface IWeekMenuRepository
public interface INotificationConfigRepository
{
    Task<List<NotificationConfig>> GetByUserAndTenantAsync(Guid userId, Guid tenantId);
    Task<List<NotificationConfig>> GetActiveConfigsForTimeAsync(DayOfWeek day, TimeSpan time);
    Task AddAsync(NotificationConfig config);
    Task UpdateAsync(NotificationConfig config);
    Task DeleteAsync(Guid id);
}

public interface IMenuRuleRepository
{
    Task<List<MenuRule>> GetActiveRulesByTenantAsync(Guid tenantId);
    Task<MenuRule?> GetByIdAsync(Guid id, Guid tenantId);
    Task<List<MenuRule>> GetByTypeAsync(Guid tenantId, MenuRuleType type);
    Task AddAsync(MenuRule rule);
    Task UpdateAsync(MenuRule rule);
    Task DeleteAsync(Guid id, Guid tenantId);
}
```

public interface IMenuDayRepository
{
    Task<List<MenuDay>> GetByWeekMenuIdAsync(string weekMenuId);
    Task<MenuDay?> GetByIdAsync(Guid id);
    Task AddAsync(MenuDay menuDay);
    Task UpdateAsync(MenuDay menuDay);
    Task DeleteAsync(Guid id);
}

public interface IShoppingListRepository
{
    Task<ShoppingList?> GetByWeekMenuIdAsync(string weekMenuId, Guid tenantId);
    Task AddAsync(ShoppingList shoppingList);
    Task UpdateAsync(ShoppingList shoppingList);
    Task DeleteAsync(Guid id, Guid tenantId);
}

public interface IInvitationRepository
{
public interface IAuthService
{
    Task<AuthResult> RegisterAsync(string email, string password, string name);
    Task<AuthResult> LoginAsync(string email, string password);
    Task<User?> GetUserFromTokenAsync(string token);
}

public interface IMenuValidationService
{
    Task<MenuValidationResult> ValidateWeekMenuAsync(WeekMenu weekMenu, Guid tenantId);
    Task<List<MenuRuleViolation>> CheckRulesAsync(WeekMenu weekMenu, List<MenuRule> rules);
    Task<List<RecipeSuggestion>> SuggestRecipesForSlotAsync(
        Guid tenantId, 
        DayOfWeek day, 
        MealType mealType, 
        WeekMenu currentWeekMenu,
        WeekMenu? previousWeekMenu
    );
}

public class MenuValidationResult
{
    public bool IsValid { get; set; }
    public List<MenuRuleViolation> Violations { get; set; }
    public List<string> Warnings { get; set; }
}

public class MenuRuleViolation
{
    public Guid RuleId { get; set; }
    public string RuleName { get; set; }
    public string Message { get; set; }
    public DayOfWeek? Day { get; set; }
    public MealType? MealType { get; set; }
    public Guid? RecipeId { get; set; }
}

public class RecipeSuggestion
{
    public Guid RecipeId { get; set; }
    public string RecipeName { get; set; }
    public int CompatibilityScore { get; set; }
    public List<string> Reasons { get; set; }
}
```lic interface IMenuScheduleRepository
{
    Task<MenuSchedule?> GetByIdAsync(Guid id, Guid tenantId);
    Task<List<MenuSchedule>> GetActiveSchedulesAsync();
    Task<List<MenuSchedule>> GetByTenantAsync(Guid tenantId);
    Task AddAsync(MenuSchedule schedule);
    Task UpdateAsync(MenuSchedule schedule);
    Task DeleteAsync(Guid id, Guid tenantId);
}

public interface INotificationConfigRepository
{
    Task<List<NotificationConfig>> GetByUserAndTenantAsync(Guid userId, Guid tenantId);
    Task<List<NotificationConfig>> GetActiveConfigsForTimeAsync(DayOfWeek day, TimeSpan time);
    Task AddAsync(NotificationConfig config);
    Task UpdateAsync(NotificationConfig config);
    Task DeleteAsync(Guid id);
}
```# External Service Interfaces

```csharp
public interface IAIRecipeService
```csharp
public interface IAIRecipeService
{
    Task<List<AIRecipeSuggestion>> SuggestRecipesByIngredientsAsync(List<string> ingredients);
    Task<List<AIRecipeResult>> SearchRecipesAsync(RecipeSearchCriteria criteria);
}

public interface IStorageService
{
    Task<string> UploadFileAsync(Guid tenantId, string folder, string fileName, Stream fileStream);
    Task DeleteFileAsync(string fileUrl);
}

public interface IEmailService
{
    Task SendInvitationEmailAsync(string toEmail, string tenantName, string invitationLink);
    Task SendWeekMenuNotificationAsync(string toEmail, WeekMenuNotificationData data);
    Task SendShoppingListNotificationAsync(string toEmail, ShoppingListNotificationData data);
}

public record AIRecipeResult(
    string Name,
    string Description,
    List<RecipeIngredientDto> Ingredients,
    string Instructions,
    int Servings
);

public record MenuRuleDto(
    Guid Id,
    string Name,
    MenuRuleType Type,
    bool IsActive,
    object Configuration, // Deserializado según tipo
    int Priority,
    DateTime CreatedAt
);

public record CreateMenuRuleCommand(
    string Name,
    MenuRuleType Type,
    object Configuration,
    int Priority
);

public record UpdateMenuRuleCommand(
    string Name,
    object Configuration,
    int Priority,
    bool IsActive
);

public record MenuValidationResultDto(
    bool IsValid,
    List<MenuRuleViolationDto> Violations,
    List<string> Warnings
);

public record MenuRuleViolationDto(
    Guid RuleId,
    string RuleName,
    string Message,
    DayOfWeek? Day,
    MealType? MealType,
    Guid? RecipeId
);

public record RecipeSuggestionDto(
    Guid RecipeId,
    string RecipeName,
    int CompatibilityScore,
    List<string> Reasons
);
```
    Task<AuthResult> RegisterAsync(string email, string password, string name);
    Task<AuthResult> LoginAsync(string email, string password);
    Task<User?> GetUserFromTokenAsync(string token);
}
```# Application DTOs

#### Application DTOs

```csharp
public record RecipeDto(
    Guid Id,
    string Name,
    string? Description,
    string Instructions,
    int Servings,
    MealType MealTypes,
    string? PhotoUrl,
    List<RecipeIngredientDto> Ingredients,
    DateTime CreatedAt
);

public record RecipeIngredientDto(
    Guid Id,
    string Name,
    decimal Quantity,
    string Unit
);

public record WeekMenuDto(
    string Id,
    int Year,
    int WeekNumber,
    string Name,
    bool IsFavorite,
    Dictionary<DayOfWeek, Dictionary<MealType, RecipeDto?>> Days,
    DateTime CreatedAt
);

public record MenuDayDto(
    Guid Id,
    DayOfWeek DayOfWeek,
    MealType MealType,
    RecipeDto Recipe
);

public record ShoppingListDto(
    Guid Id,
    string WeekMenuId,
    List<ShoppingListItemDto> Items,
    DateTime CreatedAt
);

public record ShoppingListItemDto(
    Guid Id,
    string IngredientName,
    decimal Quantity,
    string Unit,
    bool IsPurchased
);

public record TenantDto(
    Guid Id,
    string Name,
    string Slug,
    string? CustomDomain,
    TenantRole UserRole
);

public record RecipeSearchCriteria(
    string? MealType,
    List<string>? DietaryRestrictions,
    List<string>? DesiredIngredients,
    List<string>? ExcludedIngredients,
    string? DifficultyLevel,
    int? MaxPreparationTime
**NotificationSettings**
```typescript
interface NotificationSettingsProps {
  tenantSlug: string;
  userId: string;
}

// Configuración de notificaciones de menú
// Configuración de notificaciones de compras
// Día, hora y canales (email/push)
// Toggle activar/desactivar
```

**MenuRuleManager**
```typescript
interface MenuRuleManagerProps {
  tenantSlug: string;
}

// Gestión de reglas de menú
// Lista de reglas activas/inactivas
// Formulario para crear/editar reglas
// Preview de cómo afectan las reglas
// Ordenamiento por prioridad (drag & drop)
```

**MenuValidationDisplay**
```typescript
interface MenuValidationDisplayProps {
  violations: MenuRuleViolation[];
  warnings: string[];
}

// Muestra violaciones de reglas
    tenants ||--o{ recipes : "owns"
    tenants ||--o{ week_menus : "owns"
    tenants ||--o{ menus : "owns"
    tenants ||--o{ invitations : "has"
    tenants ||--o{ menu_schedules : "has"
    tenants ||--o{ shopping_lists : "owns"
    tenants ||--o{ menu_rules : "has"
```typescript
interface RecipeSuggestionPanelProps {
  tenantSlug: string;
  weekMenuId: string;
  day: DayOfWeek;
  mealType: MealType;
}

// Panel de sugerencias al asignar recetas
// Filtra recetas según reglas activas
// Muestra score de compatibilidad
// Explica por qué se sugiere cada receta
// Indica violaciones potenciales
```

**MemberManagement**
```typescript
interface MemberManagementProps {
  tenantSlug: string;
}

// Lista de miembros con roles
// Formulario de invitación
// Cambio de roles (solo owner)
// Eliminación de miembros (solo owner)
```typescript
interface TenantSelectorProps {
  tenants: Tenant[];
  currentTenant: Tenant;
  onTenantChange: (tenant: Tenant) => void;
}

// Muestra dropdown con lista de hogares del usuario
// Permite cambiar de hogar activo
// Redirige a la URL del nuevo tenant
```

**RecipeList**
```typescript
interface RecipeListProps {
  tenantSlug: string;
  searchTerm?: string;
}

// Lista paginada de recetas
// Búsqueda por nombre
// Navegación a detalle de receta
```

**RecipeForm**
```typescript
interface RecipeFormProps {
  tenantSlug: string;
  recipe?: Recipe;
  onSuccess: () => void;
}

// Formulario para crear/editar receta
// Validación con Zod
// Gestión de ingredientes dinámicos
// Upload de foto
```

**MenuPlanner**
**MenuPlanner**
```typescript
interface MenuPlannerProps {
  tenantSlug: string;
  weekMenu?: WeekMenu;
  onSuccess: () => void;
}

// Vista semanal (7 días x 3 comidas)
// Drag & drop de recetas a días/comidas
// Selector de recetas filtradas por MealType
// Botón para generar lista de compras
```

**MenuTemplateSelector**
```typescript
interface MenuTemplateSelectorProps {
  tenantSlug: string;
  onTemplateSelect: (weekMenu: WeekMenu) => void;
}

// Lista de menús semanales favoritos
// Historial de menús previos
// Preview del menú seleccionado
```

**ShoppingListEditor**
```typescript
interface ShoppingListEditorProps {
  tenantSlug: string;
  weekMenuId: string;
}

// Lista de items agrupados
// Checkbox para marcar comprados
// Edición de cantidades
// Agregar items manualmente
```
**RecipeSuggestionsByIngredients**
```typescript
interface RecipeSuggestionsByIngredientsProps {
  tenantSlug: string;
}

// Selector de ingredientes disponibles
// Toggle entre IA y recetas existentes
// Lista de sugerencias ordenadas por coincidencia
// Selección múltiple para crear menú
```

**AIRecipeSearch**
```typescript
interface AIRecipeSearchProps {
  tenantSlug: string;
}

// Formulario con criterios de búsqueda
// Tipo de comida, restricciones dietéticas
// Ingredientes deseados/excluidos
    notification_configs {
        uuid id PK
        uuid user_id FK
        uuid tenant_id FK
        string type
        int day_of_week
        time time_of_day
        int channels
        boolean is_active
        timestamp created_at
    }
    
    menu_rules {
        uuid id PK
        uuid tenant_id FK
        string name
        string type
        boolean is_active
        text configuration
        int priority
        timestamp created_at
    }
```Selector de semanas (1 o 2)
// Selector de menú plantilla
// Toggle activar/desactivar
```

**NotificationSettings**
```typescript
interface NotificationSettingsProps {
  tenantSlug: string;
  userId: string;
}

// Configuración de notificaciones de menú
// Configuración de notificaciones de compras
// Día, hora y canales (email/push)
// Toggle activar/desactivar
```

**MemberManagement**
```typescript
interface MemberManagementProps {
  tenantSlug: string;
}

// Lista de miembros con roles
// Formulario de invitación
// Cambio de roles (solo owner)
// Eliminación de miembros (solo owner)
```


## Data Models

### Entity Relationship Diagram
### Entity Relationship Diagram

```mermaid
erDiagram
    users ||--o{ user_tenants : "belongs to"
    tenants ||--o{ user_tenants : "has"
    tenants ||--o{ recipes : "owns"
    tenants ||--o{ week_menus : "owns"
    tenants ||--o{ invitations : "has"
    tenants ||--o{ menu_schedules : "has"
    tenants ||--o{ shopping_lists : "owns"
    
    week_menus ||--o{ menu_days : "contains"
    week_menus ||--o{ shopping_lists : "generates"
    week_menus ||--o{ menu_schedules : "used as template"
    
    recipes ||--o{ recipe_ingredients : "contains"
    recipes ||--o{ menu_days : "assigned to"
    
    users ||--o{ notification_configs : "has"
    tenants ||--o{ notification_configs : "scoped to"
    
    shopping_lists ||--o{ shopping_list_items : "contains"
    
    users {
        uuid id PK
        string name
        string email UK
        string photo_url
        timestamp created_at
#### notification_configs
- tenant_id: contexto del tenant
- user_id: usuario que recibe notificación
- type: Menu, ShoppingList
- channels: bitfield (1=Email, 2=Push, 3=Both)
- RLS: WHERE tenant_id = current_tenant_id() AND user_id = current_user_id()

#### menu_rules
- tenant_id: aislamiento multi-tenant
- name: nombre descriptivo de la regla
- type: tipo de regla (enum MenuRuleType)
- configuration: JSON con configuración específica según tipo
- priority: orden de aplicación (menor = mayor prioridad)
- is_active: permite activar/desactivar sin eliminar
- Índice único en (tenant_id, name)
- Índice en (tenant_id, is_active) para queries de reglas activas
- RLS: WHERE tenant_id = current_tenant_id()

**Ejemplos de configuración JSON por tipo de regla**:

NoRepeatRecipeInWeek:
```json
{
  "scope": "week",
  "applyToMealTypes": ["Breakfast", "Lunch", "Dinner"]
}
```

NoRepeatRecipeFromPreviousWeek:
```json
{
  "weeksBack": 1,
  "applyToMealTypes": ["Lunch", "Dinner"]
}
```

NoRepeatRecipeInDays:
```json
{
  "consecutiveDays": 3,
  "applyToMealTypes": ["Lunch"]
}
```

CopyMealBetweenDays:
```json
{
  "sourceDays": ["Monday", "Tuesday"],
  "targetDays": ["Wednesday", "Thursday"],
  "mealType": "Lunch",
  "copyMode": "SameRecipe"
}
```

RepeatMealPattern:
```json
{
  "pattern": [
    { "day": "Monday", "mealType": "Lunch", "copyTo": ["Wednesday"] },
    { "day": "Tuesday", "mealType": "Lunch", "copyTo": ["Thursday"] }
  ]
}
```

FreeDayRule:
```json
{
  "days": ["Sunday"],
  "allMeals": true
}
```

FreeMealRule:
```json
{
  "days": ["Sunday"],
  "mealTypes": ["Dinner"]
}
```

RequiredMealType:
```json
{
  "days": ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday"],
  "mealTypes": ["Breakfast", "Lunch", "Dinner"]
}
```

MinimumVariety:
```json
{
  "minimumDifferentRecipes": 10,
  "scope": "week",
  "applyToMealTypes": ["Lunch", "Dinner"]
}
```

MaximumRepetitions:
```json
{
  "maxRepetitions": 2,
  "scope": "week",
  "applyToMealTypes": ["Lunch"]
}
```
        string custom_domain UK
        string plan
        timestamp created_at
    }
    
    user_tenants {
        uuid id PK
        uuid user_id FK
        uuid tenant_id FK
        string role
        timestamp joined_at
    }
    
    recipes {
        uuid id PK
        uuid tenant_id FK
        string name
        text description
        text instructions
        int servings
        int meal_types
        string photo_url
        timestamp created_at
        timestamp updated_at
    }
    
    recipe_ingredients {
        uuid id PK
        uuid recipe_id FK
        string name
        decimal quantity
        string unit
    }
    
    week_menus {
        string id PK
        uuid tenant_id FK
        int year
        int week_number
        string name
        boolean is_favorite
        timestamp created_at
        timestamp updated_at
    }
    
    menu_days {
        uuid id PK
        string week_menu_id FK
        uuid recipe_id FK
        int day_of_week
        int meal_type
    }
    
    shopping_lists {
        uuid id PK
        string week_menu_id FK
        uuid tenant_id FK
        timestamp created_at
    }
    
-- INSERT: Solo owner del tenant
CREATE POLICY invitations_insert_policy ON invitations
FOR INSERT
WITH CHECK (
  tenant_id IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid() 
    AND role = 'owner'
  )
);
```

#### Política para menu_rules

```sql
-- SELECT: Usuario debe tener acceso al tenant
CREATE POLICY menu_rules_select_policy ON menu_rules
FOR SELECT
USING (
  tenant_id IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid()
  )
);

-- INSERT: Usuario debe ser member u owner del tenant
CREATE POLICY menu_rules_insert_policy ON menu_rules
FOR INSERT
WITH CHECK (
  tenant_id IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid() 
    AND role IN ('owner', 'member')
  )
);

-- UPDATE: Usuario debe ser member u owner del tenant
CREATE POLICY menu_rules_update_policy ON menu_rules
FOR UPDATE
USING (
  tenant_id IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid() 
    AND role IN ('owner', 'member')
  )
);

-- DELETE: Usuario debe ser member u owner del tenant
CREATE POLICY menu_rules_delete_policy ON menu_rules
FOR DELETE
USING (
  tenant_id IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid() 
    AND role IN ('owner', 'member')
  )
);
```     uuid id PK
        uuid tenant_id FK
        string email
        string role
        string token UK
        timestamp expires_at
        boolean is_accepted
        timestamp created_at
    }
    
    menu_schedules {
        uuid id PK
        uuid tenant_id FK
        string template_week_menu_id FK
        int execution_day
        int weeks_to_create
        boolean is_active
        timestamp created_at
    }
    
    notification_configs {
        uuid id PK
        uuid user_id FK
        uuid tenant_id FK
        string type
        int day_of_week
        time time_of_day
        int channels
        boolean is_active
        timestamp created_at
    }
```

### Database Schema Details

#### users
- Almacena información básica de usuarios
- Sincronizado con Supabase Auth
- No tiene tenant_id (usuarios pueden pertenecer a múltiples tenants)

#### tenants
- Representa cada hogar/tenant
- slug: identificador único en URLs
- custom_domain: dominio personalizado (plan premium)
- plan: free, premium

#### user_tenants
- Tabla de relación muchos a muchos
- role: owner, member, viewer
- Determina permisos del usuario en el tenant

#### recipes
- tenant_id: aislamiento multi-tenant
- photo_url: ruta en Supabase Storage
- RLS: WHERE tenant_id = current_tenant_id()

#### recipe_ingredients
- Relación 1:N con recipes
- No necesita tenant_id (hereda de recipe)
- Cascade delete cuando se elimina recipe

#### week_menus
#### recipes
- tenant_id: aislamiento multi-tenant
- meal_types: bitfield (1=Breakfast, 2=Lunch, 4=Dinner, 7=All)
- photo_url: ruta en Supabase Storage
- RLS: WHERE tenant_id = current_tenant_id()

#### recipe_ingredients
- Relación 1:N con recipes
- No necesita tenant_id (hereda de recipe)
- Cascade delete cuando se elimina recipe

#### week_menus
- tenant_id: aislamiento multi-tenant
- id: formato "YYYY-WW" (ej: "2026-02") para identificación rápida
- year: año del menú semanal (1-9999)
- week_number: número de semana ISO (1-53)
- name: nombre descriptivo del menú semanal
- is_favorite: para plantillas rápidas
- Índice único en (tenant_id, year, week_number)
- RLS: WHERE tenant_id = current_tenant_id()

#### menu_days
- Relación N:N entre week_menus y recipes
- week_menu_id: FK a week_menus
- day_of_week: 0=Domingo, 1=Lunes, ..., 6=Sábado
- meal_type: 1=Breakfast, 2=Lunch, 3=Dinner
- Cada día debe tener mínimo 3 registros (uno por tipo de comida)
- Índice único en (week_menu_id, day_of_week, meal_type)
- No necesita tenant_id (hereda de week_menu)

#### shopping_lists
- tenant_id: aislamiento multi-tenant
- week_menu_id: FK a week_menus
- Relación 1:1 con week_menu
- RLS: WHERE tenant_id = current_tenant_id()

#### shopping_list_items
- Ingredientes agregados con cantidades sumadas
- is_purchased: estado de compra
- No necesita tenant_id (hereda de shopping_list)

#### invitations
- tenant_id: tenant al que se invita
- token: UUID único para el enlace
- expires_at: 7 días desde creación
- RLS: WHERE tenant_id = current_tenant_id()

#### menu_schedules
- tenant_id: aislamiento multi-tenant
- template_week_menu_id: menú semanal usado como plantilla
- execution_day: día de la semana (0-6)
- weeks_to_create: 1 o 2
- RLS: WHERE tenant_id = current_tenant_id()

#### notification_configs
- tenant_id: contexto del tenant
- user_id: usuario que recibe notificación
- type: Menu, ShoppingList
- channels: bitfield (1=Email, 2=Push, 3=Both)
- RLS: WHERE tenant_id = current_tenant_id() AND user_id = current_user_id()
  )
);

-- INSERT: Usuario debe ser member u owner del tenant
CREATE POLICY recipes_insert_policy ON recipes
FOR INSERT
WITH CHECK (
  tenant_id IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid() 
    AND role IN ('owner', 'member')
  )
);

-- UPDATE: Usuario debe ser member u owner del tenant
CREATE POLICY recipes_update_policy ON recipes
FOR UPDATE
USING (
  tenant_id IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid() 
    AND role IN ('owner', 'member')
  )
);

-- DELETE: Usuario debe ser member u owner del tenant
CREATE POLICY recipes_delete_policy ON recipes
FOR DELETE
USING (
  tenant_id IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid() 
    AND role IN ('owner', 'member')
  )
);
```

#### Política para week_menus

```sql
-- SELECT: Usuario debe tener acceso al tenant
CREATE POLICY week_menus_select_policy ON week_menus
FOR SELECT
USING (
  tenant_id IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid()
  )
);

-- INSERT: Usuario debe ser member u owner del tenant
#### Política para week_menus

```sql
-- SELECT: Usuario debe tener acceso al tenant
CREATE POLICY week_menus_select_policy ON week_menus
FOR SELECT
USING (
  tenant_id IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid()
  )
);

-- INSERT: Usuario debe ser member u owner del tenant
CREATE POLICY week_menus_insert_policy ON week_menus
FOR INSERT
WITH CHECK (
  tenant_id IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid() 
    AND role IN ('owner', 'member')
  )
);

-- UPDATE: Usuario debe ser member u owner del tenant
CREATE POLICY week_menus_update_policy ON week_menus
FOR UPDATE
USING (
  tenant_id IN (
DELETE /api/{tenant}/schedules/{id}
Headers: Authorization: Bearer {token}
Response: 204 No Content
```

#### Menu Rule Endpoints

```
GET /api/{tenant}/menu-rules
Headers: Authorization: Bearer {token}
Response: { rules: [] }

GET /api/{tenant}/menu-rules/{id}
Headers: Authorization: Bearer {token}
Response: { rule }

POST /api/{tenant}/menu-rules
Headers: Authorization: Bearer {token}
Body: { name, type, configuration, priority }
Response: { rule }

PUT /api/{tenant}/menu-rules/{id}
Headers: Authorization: Bearer {token}
Body: { name, configuration, priority, isActive }
Response: { rule }

DELETE /api/{tenant}/menu-rules/{id}
Headers: Authorization: Bearer {token}
Response: 204 No Content

PUT /api/{tenant}/menu-rules/{id}/activate
Headers: Authorization: Bearer {token}
Response: { rule }

PUT /api/{tenant}/menu-rules/{id}/deactivate
Headers: Authorization: Bearer {token}
Response: { rule }

POST /api/{tenant}/week-menus/{id}/validate
Headers: Authorization: Bearer {token}
Response: { validationResult }

POST /api/{tenant}/week-menus/suggest-recipes
Headers: Authorization: Bearer {token}
Body: { weekMenuId, day, mealType }
Response: { suggestions: [] }
```
);

-- DELETE: Usuario debe ser member u owner del tenant
CREATE POLICY week_menus_delete_policy ON week_menus
FOR DELETE
USING (
  tenant_id IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid() 
    AND role IN ('owner', 'member')
  )
);
```

-- INSERT: Solo owner del tenant
CREATE POLICY invitations_insert_policy ON invitations
FOR INSERT
WITH CHECK (
  tenant_id IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid() 
    AND role = 'owner'
  )
);
```

#### Política para Supabase Storage

```sql
-- Lectura: Usuario debe tener acceso al tenant
CREATE POLICY storage_select_policy ON storage.objects
FOR SELECT
USING (
  bucket_id = 'recipes' AND
  (storage.foldername(name))[1] = 'tenants' AND
  (storage.foldername(name))[2]::uuid IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid()
  )
);

-- Escritura: Usuario debe ser member u owner del tenant
CREATE POLICY storage_insert_policy ON storage.objects
FOR INSERT
WITH CHECK (
  bucket_id = 'recipes' AND
  (storage.foldername(name))[1] = 'tenants' AND
  (storage.foldername(name))[2]::uuid IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid() 
    AND role IN ('owner', 'member')
  )
);
```


### API Endpoints

#### Authentication Endpoints

```
POST /api/auth/register
Body: { email, password, name }
Response: { token, user }

POST /api/auth/login
Body: { email, password }
Response: { token, user }

GET /api/auth/me
Headers: Authorization: Bearer {token}
Response: { user }
```

#### Tenant Endpoints

```
GET /api/tenants
Headers: Authorization: Bearer {token}
Response: { tenants: [{ id, name, slug, role }] }

POST /api/tenants
Headers: Authorization: Bearer {token}
Body: { name, slug }
Response: { tenant }

PUT /api/{tenant}/settings
Headers: Authorization: Bearer {token}
Body: { name, customDomain }
Response: { tenant }
```

#### Recipe Endpoints

```
GET /api/{tenant}/recipes?page=1&pageSize=20&search=
Headers: Authorization: Bearer {token}
Response: { recipes: [], total, page, pageSize }

GET /api/{tenant}/recipes/{id}
Headers: Authorization: Bearer {token}
Response: { recipe }

POST /api/{tenant}/recipes
Headers: Authorization: Bearer {token}
Body: { name, description, instructions, servings, ingredients: [] }
Response: { recipe }

PUT /api/{tenant}/recipes/{id}
Headers: Authorization: Bearer {token}
Body: { name, description, instructions, servings, ingredients: [] }
Response: { recipe }

DELETE /api/{tenant}/recipes/{id}
Headers: Authorization: Bearer {token}
Response: 204 No Content

POST /api/{tenant}/recipes/{id}/photo
Headers: Authorization: Bearer {token}
Body: multipart/form-data with photo file
Response: { photoUrl }

POST /api/{tenant}/recipes/suggest-by-ingredients
Headers: Authorization: Bearer {token}
Body: { ingredients: [], useAI: true }
Response: { suggestions: [] }

POST /api/{tenant}/recipes/search-with-ai
Headers: Authorization: Bearer {token}
Body: { mealType, dietaryRestrictions, desiredIngredients, excludedIngredients, difficultyLevel, maxPreparationTime }
Response: { recipes: [] }

POST /api/{tenant}/recipes/save-ai-recipes
Headers: Authorization: Bearer {token}
Body: { recipes: [] }
Response: { savedRecipes: [] }
```

#### Menu Endpoints

```
GET /api/{tenant}/week-menus?year=2026
Headers: Authorization: Bearer {token}
Response: { weekMenus: [] }

GET /api/{tenant}/week-menus/{id}
Headers: Authorization: Bearer {token}
Response: { weekMenu }

POST /api/{tenant}/week-menus
Headers: Authorization: Bearer {token}
Body: { year, weekNumber }
Response: { weekMenu }

PUT /api/{tenant}/week-menus/{id}
Headers: Authorization: Bearer {token}
Body: { year, weekNumber }
Response: { weekMenu }

GET /api/{tenant}/menus?favoritesOnly=false&weekMenuId=
Headers: Authorization: Bearer {token}
Response: { menus: [] }

GET /api/{tenant}/menus/{id}
Headers: Authorization: Bearer {token}
Response: { menu }

POST /api/{tenant}/menus
Headers: Authorization: Bearer {token}
Body: { name, weekStartDate, weekMenuId, days: { Monday: [recipeId], Tuesday: [] } }
Response: { menu }

PUT /api/{tenant}/menus/{id}
Headers: Authorization: Bearer {token}
Body: { name, weekStartDate, weekMenuId, days: {} }
Response: { menu }

DELETE /api/{tenant}/menus/{id}
Headers: Authorization: Bearer {token}
Response: 204 No Content

PUT /api/{tenant}/menus/{id}/favorite
Headers: Authorization: Bearer {token}
Body: { isFavorite: true }
Response: { menu }

POST /api/{tenant}/menus/from-template
Headers: Authorization: Bearer {token}
Body: { templateMenuId, name, weekStartDate, weekMenuId }
Response: { menu }
```

#### Shopping List Endpoints

```
GET /api/{tenant}/shopping-lists/by-menu/{menuId}
Headers: Authorization: Bearer {token}
Response: { shoppingList }

#### WeekMenu Endpoints

```
GET /api/{tenant}/week-menus?year=2026&favoritesOnly=false
Headers: Authorization: Bearer {token}
Response: { weekMenus: [] }

GET /api/{tenant}/week-menus/{id}
Headers: Authorization: Bearer {token}
Response: { weekMenu }

POST /api/{tenant}/week-menus
Headers: Authorization: Bearer {token}
Body: { year, weekNumber, name, days: { Monday: { Breakfast: recipeId, Lunch: recipeId, Dinner: recipeId } } }
Response: { weekMenu }

PUT /api/{tenant}/week-menus/{id}
Headers: Authorization: Bearer {token}
Body: { name, days: {} }
Response: { weekMenu }

DELETE /api/{tenant}/week-menus/{id}
Headers: Authorization: Bearer {token}
Response: 204 No Content

PUT /api/{tenant}/week-menus/{id}/favorite
Headers: Authorization: Bearer {token}
Body: { isFavorite: true }
Response: { weekMenu }

POST /api/{tenant}/week-menus/from-template
Headers: Authorization: Bearer {token}
Body: { templateWeekMenuId, name, year, weekNumber }
Response: { weekMenu }
```ETE /api/{tenant}/members/{userId}
Headers: Authorization: Bearer {token}
Response: 204 No Content
```

#### Schedule Endpoints

```
GET /api/{tenant}/schedules
Headers: Authorization: Bearer {token}
Response: { schedules: [] }

POST /api/{tenant}/schedules/menu-creation
Headers: Authorization: Bearer {token}
Body: { executionDay, weeksToCreate, templateMenuId }
Response: { schedule }

PUT /api/{tenant}/schedules/{id}
Headers: Authorization: Bearer {token}
Body: { executionDay, weeksToCreate, templateMenuId, isActive }
#### Shopping List Endpoints

```
GET /api/{tenant}/shopping-lists/by-week-menu/{weekMenuId}
Headers: Authorization: Bearer {token}
Response: { shoppingList }

POST /api/{tenant}/shopping-lists/generate
Headers: Authorization: Bearer {token}
Body: { weekMenuId }
Response: { shoppingList }

PUT /api/{tenant}/shopping-lists/{id}/items/{itemId}
Headers: Authorization: Bearer {token}
Body: { quantity, isPurchased }
Response: { item }

POST /api/{tenant}/shopping-lists/{id}/items
Headers: Authorization: Bearer {token}
Body: { ingredientName, quantity, unit }
Response: { item }

DELETE /api/{tenant}/shopping-lists/{id}/items/{itemId}
Headers: Authorization: Bearer {token}
Response: 204 No Content
```
### Authentication and Authorization Flow

#### Registration and Login Flow

```mermaid
sequenceDiagram
    participant U as Usuario
    participant F as Frontend
    participant API as Backend API
    participant SA as Supabase Auth
    participant DB as Database
    
    U->>F: Completa formulario de registro
    F->>API: POST /api/auth/register
    API->>SA: Crea usuario en Supabase Auth
    SA-->>API: Usuario creado con ID
    API->>DB: INSERT INTO users
    API->>DB: CREATE tenant con slug único
    API->>DB: INSERT INTO user_tenants (role=owner)
    API-->>F: { token, user, tenant }
    F->>F: Almacena token en localStorage
    F->>U: Redirige a /{tenant-slug}/recipes
```

#### Multi-Tenant Request Flow

```mermaid
sequenceDiagram
    participant F as Frontend
    participant TM as Tenant Middleware
    participant AM as Auth Middleware
    participant RBM as Role-Based Middleware
    participant H as Handler
    participant DB as Database (RLS)
    
    F->>TM: GET /api/{tenant-slug}/recipes
    TM->>TM: Extrae slug de URL
    TM->>DB: SELECT id FROM tenants WHERE slug = ?
#### Schedule Endpoints

```
GET /api/{tenant}/schedules
Headers: Authorization: Bearer {token}
Response: { schedules: [] }

POST /api/{tenant}/schedules/week-menu-creation
Headers: Authorization: Bearer {token}
Body: { executionDay, weeksToCreate, templateWeekMenuId }
Response: { schedule }

PUT /api/{tenant}/schedules/{id}
Headers: Authorization: Bearer {token}
Body: { executionDay, weeksToCreate, templateWeekMenuId, isActive }
Response: { schedule }

DELETE /api/{tenant}/schedules/{id}
Headers: Authorization: Bearer {token}
Response: 204 No Content
```

#### Invitation Flow

```mermaid
sequenceDiagram
    participant O as Owner
    participant F as Frontend
    participant API as Backend API
    participant ES as Email Service
    participant NU as Nuevo Usuario
    participant DB as Database
    
    O->>F: Envía invitación con email y role
    F->>API: POST /api/{tenant}/invitations
    API->>DB: INSERT INTO invitations (token, expires_at)
    API->>ES: Envía email con enlace
    ES-->>NU: Email con link /invitations/accept/{token}
    
    NU->>F: Click en enlace
    F->>API: GET /api/invitations/validate/{token}
    API->>DB: SELECT * FROM invitations WHERE token = ?
    API->>API: Valida no expirado y no aceptado
    API-->>F: { valid: true, tenantName, role }
    
    NU->>F: Acepta invitación (autenticado)
    F->>API: POST /api/invitations/accept/{token}
    API->>DB: INSERT INTO user_tenants
    API->>DB: UPDATE invitations SET is_accepted = true
    API-->>F: { tenant }
    F->>NU: Redirige a /{tenant-slug}/recipes
```


### Scheduler Service Design

#### Menu Creation Scheduler

```mermaid
sequenceDiagram
    participant S as Scheduler (Cron)
    participant DB as Database
    participant MS as Menu Service
    participant NS as Notification Service
    
    Note over S: Ejecuta cada día a las 00:00
    
    S->>DB: SELECT * FROM menu_schedules WHERE is_active = true AND execution_day = current_day
    DB-->>S: schedules[]
    
    loop Para cada schedule
        S->>DB: SELECT * FROM menus WHERE id = template_menu_id
        DB-->>S: templateMenu
        
        alt weeks_to_create = 1
            S->>MS: CreateMenuFromTemplate(templateMenu, next_monday)
        else weeks_to_create = 2
            S->>MS: CreateMenuFromTemplate(templateMenu, next_monday)
            S->>MS: CreateMenuFromTemplate(templateMenu, next_monday + 7 days)
        end
        
        MS->>DB: INSERT INTO menus
        MS->>DB: INSERT INTO menu_days
        
        S->>NS: SendMenuCreatedNotification(tenant_id, menu_id)
    end
```

#### Notification Scheduler

```mermaid
sequenceDiagram
    participant S as Scheduler (Cron)
    participant DB as Database
    participant NS as Notification Service
    participant ES as Email Service
    participant PS as Push Service
    
    Note over S: Ejecuta cada hora
    
    S->>DB: SELECT * FROM notification_configs WHERE is_active = true AND day_of_week = current_day AND time_of_day = current_hour
    DB-->>S: configs[]
    
    loop Para cada config
        alt type = Menu
            S->>DB: SELECT * FROM menus WHERE tenant_id = ? AND week_start_date = current_week
            DB-->>S: menu
            S->>NS: PrepareMenuNotification(menu)
        else type = ShoppingList
            S->>DB: SELECT * FROM shopping_lists WHERE tenant_id = ? AND menu.week_start_date = current_week
            DB-->>S: shoppingList
            S->>NS: PrepareShoppingListNotification(shoppingList)
        end
        
        alt channels includes Email
            NS->>ES: SendEmail(user.email, notification_data)
        end
        
        alt channels includes Push
            NS->>PS: SendPush(user_id, notification_data)
        end
    end
```


### AI Integration Design

#### Groq API Integration

**Service Implementation**:
```csharp
public class GroqAIService : IAIRecipeService
{
### Scheduler Service Design

#### WeekMenu Creation Scheduler

```mermaid
sequenceDiagram
    participant S as Scheduler (Cron)
    participant DB as Database
    participant WMS as WeekMenu Service
    participant NS as Notification Service
    
    Note over S: Ejecuta cada día a las 00:00
    
    S->>DB: SELECT * FROM menu_schedules WHERE is_active = true AND execution_day = current_day
    DB-->>S: schedules[]
    
    loop Para cada schedule
        S->>DB: SELECT * FROM week_menus WHERE id = template_week_menu_id
        DB-->>S: templateWeekMenu
        
        alt weeks_to_create = 1
            S->>WMS: CreateWeekMenuFromTemplate(templateWeekMenu, next_week_year, next_week_number)
        else weeks_to_create = 2
            S->>WMS: CreateWeekMenuFromTemplate(templateWeekMenu, next_week_year, next_week_number)
            S->>WMS: CreateWeekMenuFromTemplate(templateWeekMenu, next_week_year, next_week_number + 1)
        end
        
        WMS->>DB: INSERT INTO week_menus
        WMS->>DB: INSERT INTO menu_days
        
        S->>NS: SendWeekMenuCreatedNotification(tenant_id, week_menu_id)
    end
```     parts.Add("Genera 3 recetas con las siguientes características:");
        
#### Notification Scheduler

```mermaid
sequenceDiagram
    participant S as Scheduler (Cron)
    participant DB as Database
    participant NS as Notification Service
    participant ES as Email Service
    participant PS as Push Service
    
    Note over S: Ejecuta cada hora
    
    S->>DB: SELECT * FROM notification_configs WHERE is_active = true AND day_of_week = current_day AND time_of_day = current_hour
    DB-->>S: configs[]
    
    loop Para cada config
        alt type = Menu
            S->>DB: SELECT * FROM week_menus WHERE tenant_id = ? AND year = current_year AND week_number = current_week
            DB-->>S: weekMenu
            S->>NS: PrepareWeekMenuNotification(weekMenu)
        else type = ShoppingList
            S->>DB: SELECT * FROM shopping_lists WHERE tenant_id = ? AND week_menu.year = current_year AND week_menu.week_number = current_week
            DB-->>S: shoppingList
            S->>NS: PrepareShoppingListNotification(shoppingList)
        end
        
        alt channels includes Email
            NS->>ES: SendEmail(user.email, notification_data)
        end
        
        alt channels includes Push
            NS->>PS: SendPush(user_id, notification_data)
        end
    end
``` }
}
```

**Error Handling**:
- Timeout de 30 segundos para llamadas a Groq API
- Retry con backoff exponencial (3 intentos)
- Fallback a búsqueda local si Groq falla
- Validación de respuesta JSON antes de parsear
- Logging de errores para monitoreo


### Menu Rule Validation Design

#### Rule Evaluation Engine

El sistema de validación de reglas de menú evalúa todas las reglas activas de un tenant contra un menú semanal para detectar violaciones y sugerir correcciones.

**Service Implementation**:
```csharp
public class MenuValidationService : IMenuValidationService
{
    private readonly IMenuRuleRepository _ruleRepository;
    private readonly IRecipeRepository _recipeRepository;
    private readonly IWeekMenuRepository _weekMenuRepository;
    
    public async Task<MenuValidationResult> ValidateWeekMenuAsync(WeekMenu weekMenu, Guid tenantId)
    {
        var rules = await _ruleRepository.GetActiveRulesByTenantAsync(tenantId);
        var violations = await CheckRulesAsync(weekMenu, rules);
        var warnings = GenerateWarnings(weekMenu, violations);
        
        return new MenuValidationResult
        {
            IsValid = violations.Count == 0,
            Violations = violations,
            Warnings = warnings
        };
    }
    
    public async Task<List<MenuRuleViolation>> CheckRulesAsync(WeekMenu weekMenu, List<MenuRule> rules)
    {
        var violations = new List<MenuRuleViolation>();
        
        // Ordenar reglas por prioridad (menor número = mayor prioridad)
        var sortedRules = rules.OrderBy(r => r.Priority).ToList();
        
        foreach (var rule in sortedRules)
        {
            var ruleViolations = rule.Type switch
            {
                MenuRuleType.NoRepeatRecipeInWeek => CheckNoRepeatInWeek(weekMenu, rule),
                MenuRuleType.NoRepeatRecipeFromPreviousWeek => await CheckNoRepeatFromPreviousWeek(weekMenu, rule),
                MenuRuleType.NoRepeatRecipeInDays => CheckNoRepeatInDays(weekMenu, rule),
                MenuRuleType.FreeDayRule => CheckFreeDayRule(weekMenu, rule),
                MenuRuleType.FreeMealRule => CheckFreeMealRule(weekMenu, rule),
                MenuRuleType.RequiredMealType => CheckRequiredMealType(weekMenu, rule),
                MenuRuleType.ForbiddenMealType => CheckForbiddenMealType(weekMenu, rule),
                MenuRuleType.MinimumVariety => CheckMinimumVariety(weekMenu, rule),
                MenuRuleType.MaximumRepetitions => CheckMaximumRepetitions(weekMenu, rule),
                _ => new List<MenuRuleViolation>()
            };
            
            violations.AddRange(ruleViolations);
        }
        
        return violations;
    }
    
    public async Task<List<RecipeSuggestion>> SuggestRecipesForSlotAsync(
        Guid tenantId, 
        DayOfWeek day, 
        MealType mealType, 
        WeekMenu currentWeekMenu,
        WeekMenu? previousWeekMenu)
    {
        var rules = await _ruleRepository.GetActiveRulesByTenantAsync(tenantId);
        var allRecipes = await _recipeRepository.GetAllAsync(tenantId, 1, 1000);
        
        var suggestions = new List<RecipeSuggestion>();
        
        foreach (var recipe in allRecipes)
        {
            // Verificar que el MealType de la receta incluye el tipo solicitado
            if (!recipe.MealTypes.HasFlag(mealType))
                continue;
            
            var score = 100;
            var reasons = new List<string>();
            
            // Evaluar cada regla
            foreach (var rule in rules.OrderBy(r => r.Priority))
            {
                var (ruleScore, ruleReasons) = EvaluateRecipeAgainstRule(
                    recipe, day, mealType, currentWeekMenu, previousWeekMenu, rule);
                
                score += ruleScore;
                reasons.AddRange(ruleReasons);
            }
            
            if (score > 0)
            {
                suggestions.Add(new RecipeSuggestion
                {
                    RecipeId = recipe.Id,
                    RecipeName = recipe.Name,
                    CompatibilityScore = score,
                    Reasons = reasons
                });
            }
        }
        
        return suggestions.OrderByDescending(s => s.CompatibilityScore).ToList();
    }
}
```

**Auto-Correction Strategy**:

Cuando el scheduler crea menús automáticamente y detecta violaciones de reglas, intenta auto-corregir reemplazando recetas problemáticas con sugerencias compatibles:

```csharp
public class MenuAutoCorrector
{
    private readonly IMenuValidationService _validationService;
    
    public async Task<WeekMenu> AttemptAutoCorrectAsync(
        WeekMenu weekMenu, 
        List<MenuRuleViolation> violations,
        List<MenuRule> rules)
    {
        var correctedMenu = weekMenu.Clone();
        var maxAttempts = 3;
        var attempt = 0;
        
        while (violations.Any() && attempt < maxAttempts)
        {
            foreach (var violation in violations)
            {
                if (violation.RecipeId.HasValue && violation.Day.HasValue && violation.MealType.HasValue)
                {
                    // Intentar encontrar receta alternativa
                    var suggestions = await _validationService.SuggestRecipesForSlotAsync(
                        weekMenu.TenantId,
                        violation.Day.Value,
                        violation.MealType.Value,
                        correctedMenu,
                        null);
                    
                    if (suggestions.Any())
                    {
                        var bestSuggestion = suggestions.First();
                        correctedMenu.AssignRecipe(
                            violation.Day.Value,
                            violation.MealType.Value,
                            bestSuggestion.RecipeId);
                    }
                }
            }
            
            // Re-validar
            var result = await _validationService.ValidateWeekMenuAsync(correctedMenu, weekMenu.TenantId);
            violations = result.Violations;
            attempt++;
        }
        
        return correctedMenu;
    }
}
```

**Integration with Scheduler**:

El scheduler aplica reglas al crear menús automáticamente:

```csharp
public async Task CreateScheduledWeekMenuAsync(MenuSchedule schedule)
{
    var rules = await _menuRuleRepository.GetActiveRulesByTenantAsync(schedule.TenantId);
    var previousWeekMenu = await GetPreviousWeekMenuAsync(schedule.TenantId);
    
    var newWeekMenu = await CreateWeekMenuWithRulesAsync(
        schedule.TemplateWeekMenuId,
        rules,
        previousWeekMenu
    );
    
    var validationResult = await _validationService.ValidateWeekMenuAsync(newWeekMenu, schedule.TenantId);
    
    if (!validationResult.IsValid)
    {
        // Log violations y intentar auto-corrección
        _logger.LogWarning($"Menu validation failed with {validationResult.Violations.Count} violations");
        newWeekMenu = await _autoCorrector.AttemptAutoCorrectAsync(newWeekMenu, validationResult.Violations, rules);
        
        // Re-validar después de corrección
        validationResult = await _validationService.ValidateWeekMenuAsync(newWeekMenu, schedule.TenantId);
    }
    
    await _weekMenuRepository.AddAsync(newWeekMenu);
    
    // Notificar con resultado de validación
    await _notificationService.SendWeekMenuCreatedNotificationAsync(
        schedule.TenantId, 
        newWeekMenu.Id, 
        validationResult);
}
```


## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system-essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*

### Property 1: Autenticación genera perfil y token

*For any* registro exitoso de usuario, el sistema debe crear un perfil de usuario en la base de datos y generar un token JWT válido que contenga el user_id.

**Validates: Requirements 1.3, 1.4**

### Property 2: Validación de tokens en requests protegidos

*For any* solicitud a un endpoint protegido del Backend_API, el sistema debe validar el token JWT y retornar 401 Unauthorized si el token es inválido o ha expirado.

**Validates: Requirements 1.5, 1.6**

### Property 3: Creador de tenant es owner

*For any* tenant creado, el usuario que lo crea debe ser asignado automáticamente con rol de owner en la tabla user_tenants.

**Validates: Requirements 3.2**
    public async Task<List<AIRecipeResult>> SearchRecipesAsync(RecipeSearchCriteria criteria)
    {
        var prompt = BuildSearchPrompt(criteria);
        var response = await CallGroqAPI(prompt);
        return ParseRecipes(response);
    }
    
    private string BuildSearchPrompt(RecipeSearchCriteria criteria)
    {
        var parts = new List<string>();
        parts.Add("Genera 3 recetas con las siguientes características:");
        
        if (!string.IsNullOrEmpty(criteria.MealType))
            parts.Add($"- Tipo de comida: {criteria.MealType}");
            
        if (criteria.DietaryRestrictions?.Any() == true)
            parts.Add($"- Restricciones dietéticas: {string.Join(", ", criteria.DietaryRestrictions)}");
            
        if (criteria.DesiredIngredients?.Any() == true)
            parts.Add($"- Debe incluir: {string.Join(", ", criteria.DesiredIngredients)}");
            
        if (criteria.ExcludedIngredients?.Any() == true)
            parts.Add($"- NO debe incluir: {string.Join(", ", criteria.ExcludedIngredients)}");
            
        if (!string.IsNullOrEmpty(criteria.DifficultyLevel))
            parts.Add($"- Dificultad: {criteria.DifficultyLevel}");
            
        if (criteria.MaxPreparationTime.HasValue)
            parts.Add($"- Tiempo máximo de preparación: {criteria.MaxPreparationTime} minutos");
        
        parts.Add(@"
            Responde en formato JSON con esta estructura:
            [
              {
                ""name"": ""Nombre de la receta"",
                ""description"": ""Descripción breve"",
                ""ingredients"": [
                  { ""name"": ""ingrediente"", ""quantity"": 2, ""unit"": ""tazas"" }
                ],
                ""instructions"": ""Paso 1: ... Paso 2: ..."",
                ""servings"": 4,
                ""mealTypes"": [""Breakfast"", ""Lunch"", ""Dinner""]
              }
            ]
        ");
        
        return string.Join("\n", parts);
    }
}
```
### Property 12: Validación de pertenencia antes de eliminar

*For any* intento de eliminar una receta, el sistema debe validar que la receta pertenece al tenant_id del contexto actual antes de proceder con la eliminación.

**Validates: Requirements 11.2, 23.8**

### Property 13: Eliminación en cascada de recetas

*For any* receta eliminada, el sistema debe eliminar todos sus ingredientes asociados, su foto de Supabase_Storage si existe, y las asignaciones en menús donde aparece.

**Validates: Requirements 11.3, 11.4, 11.5**

### Property 14: Validación de fecha de inicio de menú

*For any* menú creado o actualizado, el sistema debe validar que la fecha de inicio (week_start_date) sea un lunes.

**Validates: Requirements 12.3**

### Property 15: Validación de recetas en menú

*For any* receta asignada a un menú, el sistema debe validar que la receta pertenece al mismo tenant que el menú.

**Validates: Requirements 12.5**

### Property 16: Clonación de menú desde plantilla

*For any* menú creado desde plantilla, el sistema debe crear una copia con todas las asignaciones de recetas del menú plantilla, asociar el nuevo menú al tenant_id del contexto, y validar que el menú plantilla pertenece al tenant actual.

**Validates: Requirements 16.4, 16.8, 16.9**

### Property 17: Búsqueda de recetas por ingredientes

*For any* búsqueda de recetas por ingredientes en el tenant, el sistema debe retornar solo recetas que contengan al menos uno de los ingredientes seleccionados, ordenadas por número de ingredientes coincidentes descendente, mostrando qué ingredientes coinciden.

**Validates: Requirements 20.4, 20.7, 20.8**

### Property 18: Validación de respuesta de IA

*For any* respuesta recibida de Groq_API, el sistema debe validar que contenga datos válidos en formato JSON antes de procesarla o mostrarla al usuario.

**Validates: Requirements 21.18**

### Property 19: Agregación de ingredientes en lista de compras

*For any* menú para el cual se genera una lista de compras, el sistema debe agregar todos los ingredientes de todas las recetas del menú, sumar las cantidades de ingredientes con el mismo nombre y unidad, y crear items separados para ingredientes con el mismo nombre pero diferentes unidades.

**Validates: Requirements 22.1, 22.2, 22.3, 22.6**

### Property 20: Gestión de estado de items de compras

*For any* item en una lista de compras, el sistema debe permitir marcarlo como comprado y desmarcarlo (round trip), y validar que cualquier cantidad editada sea mayor a 0.

**Validates: Requirements 23.2, 23.3, 23.4, 23.5**

### Property 21: Autorización basada en roles

*For any* operación que requiere permisos específicos (crear/editar/eliminar), el sistema debe validar el rol del usuario y retornar 403 Forbidden si el usuario no tiene permisos suficientes (viewer intenta modificar, o non-owner intenta gestionar miembros).

**Validates: Requirements 25.3, 25.4**

### Property 22: Prevención de inyección SQL
### Property 9: Validación de recetas

*For any* intento de crear una receta, el sistema debe validar que el nombre no esté vacío, que cada ingrediente tenga nombre, cantidad mayor a 0 y unidad válida, y que tenga al menos un MealType asignado.

**Validates: Requirements 8.3, 8.4**

### Property 9.1: Validación de MealType en asignación

*For any* asignación de receta a un MenuDay, el sistema debe validar que el MealType de la receta incluye el tipo de comida del MenuDay (usando operación bitwise AND).

**Validates: Requirements 12.5**
### Property 23: Sanitización de entradas

*For any* entrada de usuario, el sistema debe validar y sanitizar los datos antes de procesarlos o almacenarlos.

**Validates: Requirements 25.7**

### Property 24: Códigos HTTP apropiados para errores

*For any* error que ocurra en el sistema, el Backend_API debe retornar el código HTTP apropiado: 400 para errores de validación, 401 para errores de autenticación, 403 para errores de autorización, 404 para recursos no encontrados, y 500 para errores internos, incluyendo mensajes descriptivos en español.

**Validates: Requirements 27.1, 27.2, 27.3, 27.4, 27.5, 27.6**

### Property 25: Logging de errores internos

*For any* error interno (500), el sistema debe registrar el error en logs con suficiente información para debugging.

**Validates: Requirements 27.7**

### Property 26: Prevención de acceso entre tenants mediante RLS

*For any* intento de acceso a datos, las políticas RLS deben prevenir que un usuario de un tenant acceda a datos de otro tenant, incluso si hay bugs en el código de aplicación.

**Validates: Requirements 26.7**


### Property 14: Validación de estructura de WeekMenu

*For any* menú semanal creado o actualizado, el sistema debe validar que tenga un nombre no vacío, un año válido (1-9999), y un número de semana válido (1-53).

**Validates: Requirements 12.3**

### Property 15: Validación de recetas en WeekMenu

*For any* receta asignada a un menú semanal, el sistema debe validar que la receta pertenece al mismo tenant que el menú semanal y que el MealType de la receta incluye el tipo de comida al que se está asignando.

**Validates: Requirements 12.5**

### Property 16: Clonación de WeekMenu desde plantilla

*For any* menú semanal creado desde plantilla, el sistema debe crear una copia con todas las asignaciones de recetas (días y tipos de comida) del menú plantilla, asociar el nuevo menú al tenant_id del contexto, y validar que el menú plantilla pertenece al tenant actual.

**Validates: Requirements 16.4, 16.8, 16.9**
  }
}
```

### Error Categories

#### Validation Errors (400 Bad Request)
- Campos requeridos faltantes
- Formatos inválidos (email, slug, fechas)
- Valores fuera de rango (cantidad <= 0)
- Restricciones de negocio (fecha no es lunes)

Códigos de error:
### Property 19: Agregación de ingredientes en lista de compras

*For any* menú semanal para el cual se genera una lista de compras, el sistema debe agregar todos los ingredientes de todas las recetas del menú semanal (de todos los días y tipos de comida), sumar las cantidades de ingredientes con el mismo nombre y unidad, y crear items separados para ingredientes con el mismo nombre pero diferentes unidades.

**Validates: Requirements 22.1, 22.2, 22.3, 22.6**
#### Authentication Errors (401 Unauthorized)
- Token JWT ausente
- Token JWT inválido
- Token JWT expirado
- Usuario no autenticado

Códigos de error:
- `MISSING_TOKEN`: Token no proporcionado
- `INVALID_TOKEN`: Token inválido o malformado
- `EXPIRED_TOKEN`: Token expirado
- `AUTHENTICATION_REQUIRED`: Autenticación requerida

#### Authorization Errors (403 Forbidden)
- Usuario no tiene acceso al tenant
- Usuario no tiene rol suficiente para la operación
- Intento de acceso a recursos de otro tenant

Códigos de error:
- `FORBIDDEN`: Acceso denegado
- `INSUFFICIENT_PERMISSIONS`: Permisos insuficientes
- `TENANT_ACCESS_DENIED`: Acceso al tenant denegado
- `ROLE_REQUIRED`: Rol específico requerido

#### Not Found Errors (404 Not Found)
- Recurso no existe
- Tenant no encontrado
- Receta no encontrada
- Menú no encontrado

Códigos de error:
- `NOT_FOUND`: Recurso no encontrado
- `TENANT_NOT_FOUND`: Tenant no encontrado
- `RECIPE_NOT_FOUND`: Receta no encontrada
- `MENU_NOT_FOUND`: Menú no encontrado

#### Conflict Errors (409 Conflict)
- Slug de tenant ya existe
- Email de invitación ya es miembro
- Recurso en uso (receta asignada a menú)

Códigos de error:
- `CONFLICT`: Conflicto general
- `SLUG_ALREADY_EXISTS`: Slug ya existe
- `ALREADY_MEMBER`: Usuario ya es miembro
- `RESOURCE_IN_USE`: Recurso en uso

#### External Service Errors (502 Bad Gateway)
- Groq API no disponible
- Supabase Auth no responde
- Email service falla

Códigos de error:
- `EXTERNAL_SERVICE_ERROR`: Error en servicio externo
- `AI_SERVICE_UNAVAILABLE`: Servicio de IA no disponible
- `STORAGE_SERVICE_ERROR`: Error en servicio de storage

#### Internal Errors (500 Internal Server Error)
- Excepciones no manejadas
- Errores de base de datos
- Errores de configuración

Códigos de error:
- `INTERNAL_ERROR`: Error interno del servidor
- `DATABASE_ERROR`: Error de base de datos
- `CONFIGURATION_ERROR`: Error de configuración

### Error Handling Strategy

**Backend**:
1. Middleware de manejo de excepciones captura todas las excepciones
2. Excepciones de dominio se mapean a códigos HTTP apropiados
3. Excepciones no manejadas se registran y retornan 500
4. Información sensible nunca se expone en mensajes de error
5. Todos los errores incluyen traceId para correlación en logs

**Frontend**:
1. Interceptor de API captura errores HTTP
2. Errores se muestran en toast notifications
3. Errores de validación se muestran inline en formularios
4. Errores 401 redirigen a login
5. Errores 403 muestran mensaje de acceso denegado
6. Errores 500 muestran mensaje genérico amigable

### Retry Strategy

**Groq API Calls**:
- 3 intentos con backoff exponencial (1s, 2s, 4s)
- Timeout de 30 segundos por intento
- Fallback a búsqueda local si todos los intentos fallan

**Database Operations**:
- Retry automático para deadlocks (3 intentos)
- No retry para violaciones de constraints
- Transacciones con isolation level apropiado

**Storage Operations**:
- 2 intentos para uploads
- No retry para deletes
- Validación de tamaño antes de upload


## Testing Strategy

### Dual Testing Approach

El sistema implementará una estrategia de testing dual que combina unit tests y property-based tests para lograr cobertura comprehensiva:

**Unit Tests**: Verifican ejemplos específicos, casos edge, y condiciones de error
- Casos específicos que demuestran comportamiento correcto
- Puntos de integración entre componentes
- Casos edge y condiciones de error
- Mocks de servicios externos

**Property-Based Tests**: Verifican propiedades universales a través de múltiples inputs generados
- Propiedades que deben cumplirse para todos los inputs válidos
- Cobertura exhaustiva mediante randomización
- Detección de casos edge no considerados
- Validación de invariantes del sistema

Ambos tipos de tests son complementarios y necesarios: los unit tests capturan bugs concretos y validan comportamientos específicos, mientras que los property tests verifican correctitud general y descubren casos edge inesperados.

### Property-Based Testing Configuration

**Framework**: 
- Backend (.NET): FsCheck o CsCheck
- Frontend (TypeScript): fast-check

**Configuración**:
- Mínimo 100 iteraciones por property test (debido a randomización)
- Shrinking habilitado para encontrar casos mínimos que fallan
- Seeds reproducibles para debugging
- Timeout de 30 segundos por property test

**Tagging**:
Cada property test debe incluir un comentario que referencie la propiedad del documento de diseño:

```csharp
// Feature: gestion-menus-semanales-multi-tenant, Property 6: Aislamiento multi-tenant en operaciones
[Property]
public Property TenantIsolation_PreventsCrossTenantAccess()
{
    return Prop.ForAll(
        GenerateUser(),
        GenerateTenant(),
        GenerateTenant(),
        (user, tenant1, tenant2) => {
            // Test implementation
        }
    );
}
```

### Test Coverage by Layer

#### Domain Layer Tests

**Unit Tests**:
- Validación de entidades (Recipe, Menu, Tenant)
- Comportamiento de value objects (Email, Slug)
- Reglas de negocio en entidades
- Validaciones de dominio

**Property Tests**:
- Property 3: Creador de tenant es owner
- Property 9: Validación de recetas
- Property 14: Validación de fecha de inicio de menú
- Property 20: Gestión de estado de items de compras

Ejemplo:
```csharp
// Property 9: Validación de recetas
[Property]
public Property Recipe_ValidatesIngredients()
{
    return Prop.ForAll(
        Arb.Generate<string>(),
        Arb.Generate<List<RecipeIngredient>>(),
        (name, ingredients) => {
            var invalidIngredients = ingredients.Where(i => 
                string.IsNullOrEmpty(i.Name) || 
                i.Quantity <= 0 || 
                string.IsNullOrEmpty(i.Unit)
            );
            
            if (invalidIngredients.Any())
            {
                Assert.Throws<ValidationException>(() => 
                    new Recipe(name, ingredients)
                );
            }
            return true;
        }
    );
}
```

#### Application Layer Tests

**Unit Tests**:
- Handlers de comandos y queries
- Mapeo de DTOs
- Validación de casos de uso específicos
- Mocks de repositorios

**Property Tests**:
- Property 10: Asociación automática de tenant_id
- Property 16: Clonación de menú desde plantilla
- Property 19: Agregación de ingredientes en lista de compras

Ejemplo:
```csharp
// Property 19: Agregación de ingredientes en lista de compras
[Property]
public Property ShoppingList_AggregatesIngredients()
{
    return Prop.ForAll(
        GenerateMenu(),
        (menu) => {
            var handler = new GenerateShoppingListHandler(repository);
            var result = handler.Handle(new GenerateShoppingListCommand(menu.Id));
            
            // Verificar que todos los ingredientes están presentes
            var allIngredients = menu.Days
                .SelectMany(d => d.Recipes)
                .SelectMany(r => r.Ingredients);
            
            foreach (var ingredient in allIngredients)
            {
                var item = result.Items.FirstOrDefault(i => 
                    i.IngredientName == ingredient.Name && 
                    i.Unit == ingredient.Unit
                );
                Assert.NotNull(item);
            }
            
            // Verificar que cantidades están sumadas
            var groupedIngredients = allIngredients
                .GroupBy(i => new { i.Name, i.Unit })
                .Select(g => new { 
                    g.Key.Name, 
                    g.Key.Unit, 
                    TotalQuantity = g.Sum(i => i.Quantity) 
                });
            
            foreach (var group in groupedIngredients)
            {
                var item = result.Items.First(i => 
                    i.IngredientName == group.Name && 
                    i.Unit == group.Unit
                );
                Assert.Equal(group.TotalQuantity, item.Quantity);
            }
            
            return true;
        }
    );
}
```

#### Infrastructure Layer Tests

**Unit Tests**:
- Repositorios con base de datos en memoria
- Servicios externos con mocks
- Configuración de EF Core
- Mapeo de entidades

**Property Tests**:
- Property 11: Almacenamiento de fotos con ruta correcta
- Property 22: Prevención de inyección SQL

#### WebAPI Layer Tests

**Unit Tests**:
- Controladores con mocks de handlers
- Middleware de tenant extraction
- Filtros de autorización
- Validación de requests

**Property Tests**:
- Property 2: Validación de tokens en requests protegidos
- Property 6: Aislamiento multi-tenant en operaciones
- Property 21: Autorización basada en roles
- Property 24: Códigos HTTP apropiados para errores

Ejemplo:
```csharp
// Property 6: Aislamiento multi-tenant en operaciones
Ejemplo:
```csharp
// Property 19: Agregación de ingredientes en lista de compras
[Property]
public Property ShoppingList_AggregatesIngredients()
{
    return Prop.ForAll(
        GenerateWeekMenu(),
        (weekMenu) => {
            var handler = new GenerateShoppingListHandler(repository);
            var result = handler.Handle(new GenerateShoppingListCommand(weekMenu.Id));
            
            // Verificar que todos los ingredientes están presentes
            var allIngredients = weekMenu.Days
                .SelectMany(d => d.Recipe.Ingredients);
            
            foreach (var ingredient in allIngredients)
            {
                var item = result.Items.FirstOrDefault(i => 
                    i.IngredientName == ingredient.Name && 
                    i.Unit == ingredient.Unit
                );
                Assert.NotNull(item);
            }
            
            // Verificar que cantidades están sumadas
            var groupedIngredients = allIngredients
                .GroupBy(i => new { i.Name, i.Unit })
                .Select(g => new { 
                    g.Key.Name, 
                    g.Key.Unit, 
                    TotalQuantity = g.Sum(i => i.Quantity) 
                });
            
            foreach (var group in groupedIngredients)
            {
                var item = result.Items.First(i => 
                    i.IngredientName == group.Name && 
                    i.Unit == group.Unit
                );
                Assert.Equal(group.TotalQuantity, item.Quantity);
            }
            
            return true;
        }
    );
}
```roperty 8: RLS en Storage
- Property 26: Prevención de acceso entre tenants mediante RLS

Ejemplo:
```sql
-- Property 7: RLS en todas las tablas con tenant_id
-- Test ejecutado con diferentes usuarios y tenants
DO $$
DECLARE
    user1_id uuid := gen_random_uuid();
    user2_id uuid := gen_random_uuid();
    tenant1_id uuid := gen_random_uuid();
    tenant2_id uuid := gen_random_uuid();
    recipe_id uuid;
BEGIN
    -- Setup: user1 en tenant1, user2 en tenant2
    INSERT INTO users (id, name, email) VALUES (user1_id, 'User 1', 'user1@test.com');
    INSERT INTO users (id, name, email) VALUES (user2_id, 'User 2', 'user2@test.com');
    INSERT INTO tenants (id, name, slug) VALUES (tenant1_id, 'Tenant 1', 'tenant1');
    INSERT INTO tenants (id, name, slug) VALUES (tenant2_id, 'Tenant 2', 'tenant2');
    INSERT INTO user_tenants (user_id, tenant_id, role) VALUES (user1_id, tenant1_id, 'owner');
    INSERT INTO user_tenants (user_id, tenant_id, role) VALUES (user2_id, tenant2_id, 'owner');
    
    -- user1 crea receta en tenant1
    SET LOCAL app.current_user_id = user1_id;
    INSERT INTO recipes (id, tenant_id, name, instructions, servings) 
    VALUES (gen_random_uuid(), tenant1_id, 'Recipe 1', 'Instructions', 4)
    RETURNING id INTO recipe_id;
    
    -- user2 intenta acceder a receta de tenant1
    SET LOCAL app.current_user_id = user2_id;
    ASSERT (SELECT COUNT(*) FROM recipes WHERE id = recipe_id) = 0, 
        'RLS debe prevenir acceso entre tenants';
    
    -- user1 puede acceder a su receta
    SET LOCAL app.current_user_id = user1_id;
    ASSERT (SELECT COUNT(*) FROM recipes WHERE id = recipe_id) = 1,
        'RLS debe permitir acceso al propio tenant';
END $$;
```

### Integration Tests

**Scope**: Tests end-to-end que verifican flujos completos

**Scenarios**:
1. Registro → Crear tenant → Crear receta → Crear menú → Generar lista de compras
2. Login → Seleccionar tenant → Buscar recetas con IA → Guardar receta → Agregar a menú
3. Owner → Invitar miembro → Miembro acepta → Miembro crea receta
4. Programar creación de menú → Scheduler ejecuta → Menú creado automáticamente
5. Configurar notificaciones → Scheduler ejecuta → Notificación enviada

**Tools**:
- Backend: xUnit con WebApplicationFactory
- Frontend: Playwright para E2E tests
- Base de datos: Testcontainers con PostgreSQL

### Performance Tests

**Load Testing**:
- 100 usuarios concurrentes
- 1000 requests por minuto
- Tiempo de respuesta < 500ms para 95% de requests

**Stress Testing**:
- Identificar límites del sistema
- Comportamiento bajo carga extrema
- Recuperación después de sobrecarga

**Tools**: k6 o Artillery

### Security Tests

**Penetration Testing**:
- Intentos de acceso entre tenants
- Inyección SQL
- XSS en inputs
- CSRF en formularios

**Automated Security Scanning**:
- OWASP ZAP para vulnerabilidades web
- Snyk para dependencias vulnerables
- SonarQube para code smells de seguridad

### Test Data Generators

**Property Test Generators**:

```csharp
public static class Generators
{
    public static Gen<User> GenerateUser() =>
        from id in Arb.Generate<Guid>()
        from name in Arb.Generate<NonEmptyString>()
        from email in GenerateEmail()
        select new User(id, name.Get, email);
    
    public static Gen<Email> GenerateEmail() =>
        from local in Arb.Generate<NonEmptyString>()
        from domain in Arb.Generate<NonEmptyString>()
        select new Email($"{local.Get}@{domain.Get}.com");
    
    public static Gen<Tenant> GenerateTenant() =>
        from id in Arb.Generate<Guid>()
        from name in Arb.Generate<NonEmptyString>()
        from slug in GenerateSlug()
        select new Tenant(id, name.Get, slug);
    
    public static Gen<Slug> GenerateSlug() =>
        from str in Arb.Generate<NonEmptyString>()
        let cleaned = Regex.Replace(str.Get.ToLower(), "[^a-z0-9-]", "")
        where !string.IsNullOrEmpty(cleaned)
        select new Slug(cleaned);
    
    public static Gen<Recipe> GenerateRecipe() =>
        from id in Arb.Generate<Guid>()
        from tenantId in Arb.Generate<Guid>()
        from name in Arb.Generate<NonEmptyString>()
        from servings in Gen.Choose(1, 10)
        from ingredients in GenerateIngredients()
        select new Recipe(id, tenantId, name.Get, "Instructions", servings, ingredients);
    
    public static Gen<List<RecipeIngredient>> GenerateIngredients() =>
        from count in Gen.Choose(1, 10)
        from ingredients in Gen.ListOf(count, GenerateIngredient())
**Scenarios**:
1. Registro → Crear tenant → Crear receta → Crear menú semanal → Generar lista de compras
2. Login → Seleccionar tenant → Buscar recetas con IA → Guardar receta → Agregar a menú semanal
3. Owner → Invitar miembro → Miembro acepta → Miembro crea receta
4. Programar creación de menú semanal → Scheduler ejecuta → Menú semanal creado automáticamente
5. Configurar notificaciones → Scheduler ejecuta → Notificación enviadadades")
        select new RecipeIngredient(name.Get, quantity, unit);
    
    public static Gen<Menu> GenerateMenu() =>
        from id in Arb.Generate<Guid>()
        from tenantId in Arb.Generate<Guid>()
        from name in Arb.Generate<NonEmptyString>()
        from weekStart in GenerateMonday()
        from days in GenerateMenuDays()
        select new Menu(id, tenantId, name.Get, weekStart, days);
    
    public static Gen<DateTime> GenerateMonday() =>
        from date in Arb.Generate<DateTime>()
        let monday = date.AddDays(-(int)date.DayOfWeek + (int)DayOfWeek.Monday)
        select monday.Date;
}
```

### CI/CD Integration

**Pipeline Stages**:
1. Build
2. Unit Tests (paralelo)
3. Property Tests (paralelo)
4. Integration Tests
5. Security Scan
6. Deploy to Staging
7. E2E Tests on Staging
8. Deploy to Production

**Quality Gates**:
- Cobertura de código >= 90%
- Todos los property tests pasan (100 iteraciones)
- Todos los unit tests pasan
- Todos los integration tests pasan
- Sin vulnerabilidades críticas o altas
- Performance tests dentro de SLA

**Test Execution Time**:
- Unit tests: < 2 minutos
- Property tests: < 5 minutos
- Integration tests: < 10 minutos
- E2E tests: < 15 minutos
- Total pipeline: < 35 minutos


## Deployment Considerations

### Infrastructure Architecture

```mermaid
graph TB
    subgraph "Vercel"
        NextJS[Next.js Frontend]
        Edge[Edge Functions]
    end
    
    subgraph "Google Cloud"
        LB[Load Balancer]
        API1[Backend API Instance 1]
        API2[Backend API Instance 2]
        Scheduler[Scheduler Service]
        Redis[Redis Cache]
    end
    public static Gen<Recipe> GenerateRecipe() =>
        from id in Arb.Generate<Guid>()
        from tenantId in Arb.Generate<Guid>()
        from name in Arb.Generate<NonEmptyString>()
        from servings in Gen.Choose(1, 10)
        from mealTypes in GenerateMealTypes()
        from ingredients in GenerateIngredients()
        select new Recipe(id, tenantId, name.Get, "Instructions", servings, mealTypes, ingredients);
    
    public static Gen<MealType> GenerateMealTypes() =>
        from breakfast in Arb.Generate<bool>()
        from lunch in Arb.Generate<bool>()
        from dinner in Arb.Generate<bool>()
        let mealType = (breakfast ? MealType.Breakfast : MealType.None) |
                      (lunch ? MealType.Lunch : MealType.None) |
                      (dinner ? MealType.Dinner : MealType.None)
        where mealType != MealType.None
        select mealType;
    
    public static Gen<List<RecipeIngredient>> GenerateIngredients() =>
        from count in Gen.Choose(1, 10)
        from ingredients in Gen.ListOf(count, GenerateIngredient())
        select ingredients;
    
    public static Gen<RecipeIngredient> GenerateIngredient() =>
        from name in Arb.Generate<NonEmptyString>()
        from quantity in Gen.Choose(1, 1000).Select(x => (decimal)x / 10)
        from unit in Gen.Elements("gramos", "tazas", "cucharadas", "unidades")
        select new RecipeIngredient(name.Get, quantity, unit);
    
    public static Gen<WeekMenu> GenerateWeekMenu() =>
        from id in GenerateWeekMenuId()
        from tenantId in Arb.Generate<Guid>()
        from name in Arb.Generate<NonEmptyString>()
        from year in Gen.Choose(2024, 2030)
        from weekNumber in Gen.Choose(1, 53)
        from isFavorite in Arb.Generate<bool>()
        from days in GenerateMenuDays()
        select new WeekMenu(id, tenantId, name.Get, year, weekNumber, isFavorite, days);
    
    public static Gen<string> GenerateWeekMenuId() =>
        from year in Gen.Choose(2024, 2030)
        from weekNumber in Gen.Choose(1, 53)
        select $"{year}-{weekNumber:D2}";
    
    public static Gen<List<MenuDay>> GenerateMenuDays() =>
        from days in Gen.Sequence(
            from dayOfWeek in Gen.Elements(Enum.GetValues<DayOfWeek>())
            from breakfast in GenerateRecipe()
            from lunch in GenerateRecipe()
            from dinner in GenerateRecipe()
            select new[] {
                new MenuDay(Guid.NewGuid(), "", dayOfWeek, MealType.Breakfast, breakfast.Id),
                new MenuDay(Guid.NewGuid(), "", dayOfWeek, MealType.Lunch, lunch.Id),
                new MenuDay(Guid.NewGuid(), "", dayOfWeek, MealType.Dinner, dinner.Id)
            }
        )
        select days.SelectMany(x => x).ToList();
}
``` Scheduler --> PG
    Scheduler --> Email
    Scheduler --> Push
```

### Frontend Deployment (Vercel)

**Configuration**:
```json
{
  "buildCommand": "npm run build",
  "outputDirectory": ".next",
  "framework": "nextjs",
  "regions": ["iad1"],
  "env": {
    "NEXT_PUBLIC_API_URL": "https://api.menuapp.com",
    "NEXT_PUBLIC_SUPABASE_URL": "https://xxx.supabase.co",
    "NEXT_PUBLIC_SUPABASE_ANON_KEY": "xxx"
  }
}
```

**Features**:
- Automatic deployments from main branch
- Preview deployments for pull requests
- Edge Functions for server-side rendering
- CDN distribution global
- Automatic HTTPS
- Custom domain support

**Performance Optimizations**:
- Image optimization con next/image
- Code splitting automático
- Static generation para páginas públicas
- Incremental Static Regeneration para contenido dinámico
- Edge caching con stale-while-revalidate

### Backend Deployment (Google Cloud)

**Container Configuration**:

Dockerfile:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["MenuApp.WebAPI/MenuApp.WebAPI.csproj", "MenuApp.WebAPI/"]
COPY ["MenuApp.Application/MenuApp.Application.csproj", "MenuApp.Application/"]
COPY ["MenuApp.Domain/MenuApp.Domain.csproj", "MenuApp.Domain/"]
COPY ["MenuApp.Infrastructure/MenuApp.Infrastructure.csproj", "MenuApp.Infrastructure/"]
RUN dotnet restore "MenuApp.WebAPI/MenuApp.WebAPI.csproj"
COPY . .
WORKDIR "/src/MenuApp.WebAPI"
RUN dotnet build "MenuApp.WebAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MenuApp.WebAPI.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MenuApp.WebAPI.dll"]
```

**Cloud Run Configuration**:
```yaml
apiVersion: serving.knative.dev/v1
kind: Service
metadata:
  name: menuapp-api
spec:
  template:
    metadata:
      annotations:
        autoscaling.knative.dev/minScale: "2"
        autoscaling.knative.dev/maxScale: "10"
    spec:
      containers:
      - image: gcr.io/project-id/menuapp-api:latest
        ports:
        - containerPort: 80
        env:
        - name: ASPNETCORE_ENVIRONMENT
          value: "Production"
        - name: ConnectionStrings__DefaultConnection
          valueFrom:
            secretKeyRef:
              name: db-connection
              key: connection-string
        - name: Groq__ApiKey
          valueFrom:
            secretKeyRef:
              name: groq-api-key
              key: api-key
        - name: JWT__Secret
          valueFrom:
            secretKeyRef:
              name: jwt-secret
              key: secret
        resources:
          limits:
            memory: "512Mi"
            cpu: "1000m"
          requests:
            memory: "256Mi"
            cpu: "500m"
        livenessProbe:
          httpGet:
            path: /health
            port: 80
          initialDelaySeconds: 30
          periodSeconds: 10
        readinessProbe:
          httpGet:
            path: /health/ready
            port: 80
          initialDelaySeconds: 5
          periodSeconds: 5
```

**Scaling Strategy**:
- Minimum 2 instances para alta disponibilidad
- Maximum 10 instances para control de costos
- Auto-scaling basado en CPU (70% threshold)
- Auto-scaling basado en requests (80% threshold)
- Scale-to-zero deshabilitado para latencia consistente

### Scheduler Service Deployment

**Cloud Scheduler Configuration**:
```yaml
# Menu Creation Job
name: menu-creation-scheduler
schedule: "0 0 * * *"  # Diario a medianoche
timeZone: "America/Mexico_City"
httpTarget:
  uri: "https://api.menuapp.com/internal/scheduler/create-menus"
  httpMethod: POST
  headers:
    Content-Type: "application/json"
  oidcToken:
    serviceAccountEmail: "scheduler@project-id.iam.gserviceaccount.com"

# Notification Job
name: notification-scheduler
schedule: "0 * * * *"  # Cada hora
timeZone: "America/Mexico_City"
httpTarget:
  uri: "https://api.menuapp.com/internal/scheduler/send-notifications"
  httpMethod: POST
  headers:
    Content-Type: "application/json"
  oidcToken:
    serviceAccountEmail: "scheduler@project-id.iam.gserviceaccount.com"
```

### Database Deployment (Supabase)

**Configuration**:
- PostgreSQL 15
- Region: us-east-1 (primary)
- Instance: db.t3.medium (2 vCPU, 4 GB RAM)
- Storage: 100 GB SSD con auto-scaling
- Backups: Daily automated backups con 7 días de retención
- Point-in-time recovery habilitado

**Connection Pooling**:
```
Max connections: 100
Pool mode: Transaction
Default pool size: 20
```

**RLS Policies**:
- Habilitado en todas las tablas con tenant_id
- Políticas aplicadas automáticamente
- Performance optimizado con índices en tenant_id

**Migrations**:
- Versionadas con EF Core Migrations
- Aplicadas automáticamente en deployment
- Rollback plan para cada migration
**Cloud Scheduler Configuration**:
```yaml
# WeekMenu Creation Job
name: week-menu-creation-scheduler
schedule: "0 0 * * *"  # Diario a medianoche
timeZone: "America/Mexico_City"
httpTarget:
  uri: "https://api.menuapp.com/internal/scheduler/create-week-menus"
  httpMethod: POST
  headers:
    Content-Type: "application/json"
  oidcToken:
    serviceAccountEmail: "scheduler@project-id.iam.gserviceaccount.com"

# Notification Job
name: notification-scheduler
schedule: "0 * * * *"  # Cada hora
timeZone: "America/Mexico_City"
httpTarget:
  uri: "https://api.menuapp.com/internal/scheduler/send-notifications"
  httpMethod: POST
  headers:
    Content-Type: "application/json"
  oidcToken:
    serviceAccountEmail: "scheduler@project-id.iam.gserviceaccount.com"
```
-- Write policy
CREATE POLICY "Members can upload files to their tenant"
ON storage.objects FOR INSERT
WITH CHECK (
  bucket_id = 'recipes' AND
  (storage.foldername(name))[2]::uuid IN (
    SELECT tenant_id FROM user_tenants 
    WHERE user_id = auth.uid() AND role IN ('owner', 'member')
  )
);
```

**CDN Configuration**:
- CloudFlare CDN para distribución global
- Cache TTL: 1 año para imágenes
- Automatic image optimization
- WebP conversion automática

### Environment Variables

**Frontend (.env.production)**:
```bash
NEXT_PUBLIC_API_URL=https://api.menuapp.com
NEXT_PUBLIC_SUPABASE_URL=https://xxx.supabase.co
NEXT_PUBLIC_SUPABASE_ANON_KEY=xxx
NEXT_PUBLIC_GROQ_API_URL=https://api.groq.com
```

**Backend (appsettings.Production.json)**:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=xxx.supabase.co;Database=postgres;Username=postgres;Password=xxx"
  },
  "JWT": {
    "Secret": "xxx",
    "Issuer": "menuapp.com",
    "Audience": "menuapp.com",
    "ExpirationMinutes": 1440
  },
  "Supabase": {
    "Url": "https://xxx.supabase.co",
    "Key": "xxx",
    "StorageBucket": "recipes"
  },
  "Groq": {
    "ApiKey": "xxx",
    "ApiUrl": "https://api.groq.com/openai/v1",
    "Model": "mixtral-8x7b-32768",
    "MaxTokens": 2000
  },
  "Email": {
    "Provider": "SendGrid",
    "ApiKey": "xxx",
    "FromEmail": "noreply@menuapp.com",
    "FromName": "MenuApp"
  },
  "Redis": {
    "ConnectionString": "xxx.redis.cache.windows.net:6380,password=xxx,ssl=True"
  },
  "Cors": {
    "AllowedOrigins": ["https://menuapp.com", "https://www.menuapp.com"]
  }
}
```

### Monitoring and Observability

**Logging**:
- Structured logging con Serilog
- Log aggregation en Google Cloud Logging
- Log levels: Debug (dev), Information (staging), Warning (prod)
- Sensitive data masking automático

**Metrics**:
- Application metrics con Prometheus
- Infrastructure metrics con Google Cloud Monitoring
- Custom metrics:
  - Request latency por endpoint
  - Tenant isolation violations
  - AI API call success rate
  - Database query performance
  - Cache hit rate

**Tracing**:
- Distributed tracing con OpenTelemetry
- Trace correlation con traceId
- Span annotations para operaciones críticas
- Performance profiling en staging

**Alerting**:
- Error rate > 1%: Alert to on-call
- Response time p95 > 1s: Warning
- Database connections > 80%: Warning
- Tenant isolation violation: Critical alert
- AI API failures > 10%: Warning
- Disk usage > 80%: Warning

**Dashboards**:
- System health overview
- Per-tenant metrics
- API performance
- Database performance
- External service health
- Security events

### Security Considerations

**HTTPS/TLS**:
- TLS 1.3 obligatorio
- Automatic certificate management con Let's Encrypt
- HSTS headers habilitados
- Certificate pinning en mobile apps

**Secrets Management**:
- Google Secret Manager para secrets
- Rotation automática de secrets cada 90 días
- Secrets nunca en código o logs
- Acceso a secrets con service accounts

**Network Security**:
- VPC para backend services
- Private IP para database
- Cloud Armor para DDoS protection
- Rate limiting: 100 requests/minute por IP
- WAF rules para common attacks

**Authentication**:
- JWT tokens con RS256
- Token expiration: 24 horas
- Refresh tokens: 30 días
- Token revocation list en Redis
- MFA opcional para owners

**Authorization**:
- Role-based access control (RBAC)
- Tenant isolation en todas las capas
- RLS en database
- API authorization filters
- Audit logging de acciones sensibles

### Disaster Recovery

**Backup Strategy**:
- Database: Daily automated backups
- Point-in-time recovery: 7 días
- Storage: Versioning habilitado
- Configuration: Version controlled en Git

**Recovery Procedures**:
- RTO (Recovery Time Objective): 4 horas
- RPO (Recovery Point Objective): 1 hora
- Automated failover para database
- Manual failover para application
- Documented runbooks para recovery

**Testing**:
- Disaster recovery drill: Quarterly
- Backup restoration test: Monthly
- Failover test: Quarterly

### Cost Optimization

**Estimated Monthly Costs** (100 tenants, 500 users):

- Vercel: $20 (Pro plan)
- Google Cloud Run: $50 (2 instances)
- Google Cloud Scheduler: $5
- Supabase: $25 (Pro plan)
- Redis: $30 (Basic tier)
- Groq API: $50 (estimated usage)
- SendGrid: $15 (Essentials plan)
- Monitoring: $20
- **Total: ~$215/month**

**Scaling Costs** (1000 tenants, 5000 users):
- Vercel: $20
- Google Cloud Run: $200 (auto-scaling)
- Supabase: $100 (Scale plan)
- Redis: $100 (Standard tier)
- Groq API: $300 (increased usage)
- SendGrid: $50
- **Total: ~$800/month**

**Cost Optimization Strategies**:
- Cache frequently accessed data en Redis
- Optimize database queries con índices
- Use CDN para static assets
- Implement request batching para AI API
- Monitor y optimize cold starts
- Use spot instances para non-critical workloads

### CI/CD Pipeline

**GitHub Actions Workflow**:

```yaml
name: Deploy

on:
  push:
    branches: [main]
  pull_request:
    branches: [main]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: 8.0.x
      - name: Restore dependencies
        run: dotnet restore
      - name: Build
        run: dotnet build --no-restore
      - name: Unit Tests
        run: dotnet test --no-build --filter Category=Unit
      - name: Property Tests
        run: dotnet test --no-build --filter Category=Property
      - name: Integration Tests
        run: dotnet test --no-build --filter Category=Integration
      - name: Security Scan
        uses: snyk/actions/dotnet@master
        env:
          SNYK_TOKEN: ${{ secrets.SNYK_TOKEN }}

  deploy-backend:
    needs: test
    if: github.ref == 'refs/heads/main'
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - name: Build Docker image
        run: docker build -t gcr.io/${{ secrets.GCP_PROJECT }}/menuapp-api:${{ github.sha }} .
      - name: Push to GCR
        run: |
          echo ${{ secrets.GCP_SA_KEY }} | docker login -u _json_key --password-stdin https://gcr.io
          docker push gcr.io/${{ secrets.GCP_PROJECT }}/menuapp-api:${{ github.sha }}
      - name: Deploy to Cloud Run
        run: |
          gcloud run deploy menuapp-api \
            --image gcr.io/${{ secrets.GCP_PROJECT }}/menuapp-api:${{ github.sha }} \
            --platform managed \
            --region us-central1 \
            --allow-unauthenticated

  deploy-frontend:
    needs: test
    if: github.ref == 'refs/heads/main'
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - name: Deploy to Vercel
        uses: amondnet/vercel-action@v20
        with:
          vercel-token: ${{ secrets.VERCEL_TOKEN }}
          vercel-org-id: ${{ secrets.VERCEL_ORG_ID }}
          vercel-project-id: ${{ secrets.VERCEL_PROJECT_ID }}
          vercel-args: '--prod'
```

### Post-Deployment Verification

**Smoke Tests**:
1. Health check endpoint responde 200
2. Authentication flow funciona
3. Crear tenant funciona
4. Crear receta funciona
5. Generar lista de compras funciona
6. AI search funciona

**Monitoring**:
- Error rate < 0.1% en primeros 30 minutos
- Response time p95 < 500ms
- No tenant isolation violations
- All external services healthy

**Rollback Plan**:
- Automatic rollback si health checks fallan
- Manual rollback disponible en 5 minutos
- Database migrations reversibles
- Feature flags para disable features

**Smoke Tests**:
1. Health check endpoint responde 200
2. Authentication flow funciona
3. Crear tenant funciona
4. Crear receta funciona
5. Crear menú semanal funciona
6. Generar lista de compras funciona
7. AI search funciona