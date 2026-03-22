# Implementation Plan: Gestión de Menús Semanales Multi-Tenant

## Overview

Sistema web multi-tenant para gestión de menús semanales con arquitectura hexagonal en .NET 8+ (backend) y Next.js 14+ con TypeScript (frontend). Incluye autenticación con Supabase Auth, base de datos PostgreSQL con Row Level Security, integración con Groq API para generación de recetas con IA, programación de creación automática de menús, y sistema de notificaciones por email y push.

## Tasks

- [X] 1. Setup project structure and core infrastructure
  - Create .NET solution with hexagonal architecture layers (Domain, Application, Infrastructure, WebAPI)
  - Create Next.js 14+ project with App Router and TypeScript
  - Configure Supabase connection and authentication
  - Setup development environment configuration files
  - _Requirements: 29.1, 29.2, 29.3_

- [ ] 2. Implement Domain Layer - Core Entities and Value Objects
  - [X] 2.1 Create value objects (Email, Slug, TenantRole, NotificationChannel, DayOfWeek)
    - Implement Email value object with validation
    - Implement Slug value object with alphanumeric and hyphen validation
    - Implement TenantRole enum (owner, member, viewer)
    - Implement NotificationChannel flags enum (Email, Push)
    - _Requirements: 3.4, 7.1_

  - [ ] 2.2 Create User entity with profile management
    - Implement User entity with Id, Name, Email, PhotoUrl, CreatedAt
    - Add UpdateProfile method with validation
    - _Requirements: 1.3, 2.1, 2.2, 2.3_

  - [ ] 2.3 Create Tenant entity with multi-tenant support
    - Implement Tenant entity with Id, Name, Slug, CustomDomain, Plan, CreatedAt
    - Add UpdateName, SetCustomDomain, UpgradePlan methods
    - Validate slug uniqueness constraint
    - _Requirements: 3.1, 3.3, 3.4, 24.1, 24.2, 24.3_

  - [ ]* 2.4 Write property test for Tenant entity
    - **Property 3: Creador de tenant es owner**
    - **Property 4: Unicidad de slug**
    - **Validates: Requirements 3.2, 3.3, 3.4**


  - [ ] 2.5 Create Recipe and RecipeIngredient entities
    - Implement Recipe entity with Id, TenantId, Name, Description, Instructions, Servings, MealTypes (flags enum), PhotoUrl, Ingredients
    - Implement RecipeIngredient entity with Id, RecipeId, Name, Quantity, Unit
    - Add validation for recipe name not empty
    - Add validation for ingredients (name not empty, quantity > 0, unit valid)
    - Add validation for MealTypes (at least one meal type selected)
    - Add Update, AddIngredient, RemoveIngredient, UpdatePhoto methods
    - _Requirements: 8.1, 8.2, 8.3, 8.4, 8.5, 10.1, 10.2_

  - [ ]* 2.6 Write property test for Recipe validation
    - **Property 9: Validación de recetas**
    - **Property 9.1: Validación de MealType en recetas**
    - **Validates: Requirements 8.3, 8.4**

  - [ ] 2.7 Create WeekMenu entity with year-week format
    - Implement WeekMenu entity with Id (format "YYYY-WW"), TenantId, Year, WeekNumber, Name, IsFavorite, Days
    - Add GenerateId static method for ID generation
    - Add Update, ToggleFavorite, AssignRecipe, RemoveRecipe methods
    - Add validation for minimum 3 MenuDay records per day (one per meal type)
    - _Requirements: 12.1, 17.7_

  - [ ] 2.8 Create MenuDay entity
    - Implement MenuDay entity with Id, WeekMenuId, DayOfWeek, MealType, RecipeId
    - Add validation for MealType (Breakfast, Lunch, Dinner)
    - Add validation that each day must have at least 3 MenuDay records (one per meal type)
    - _Requirements: 12.1, 12.2, 12.3, 12.4, 12.5, 13.4, 14.1, 14.2, 14.3_

  - [ ]* 2.9 Write property test for WeekMenu validation
    - **Property 14: Validación de recetas en WeekMenu**
    - **Property 15: Validación de meal types en MenuDay**
    - **Validates: Requirements 12.3, 12.5**

  - [ ] 2.10 Create ShoppingList and ShoppingListItem entities
    - Implement ShoppingList entity with Id, WeekMenuId, TenantId, Items
    - Implement ShoppingListItem entity with Id, ShoppingListId, IngredientName, Quantity, Unit, IsPurchased
    - Add AddItem, MarkItemAsPurchased, UpdateItemQuantity, RemoveItem methods
    - Add MarkAsPurchased, Unmark, UpdateQuantity methods to ShoppingListItem
    - _Requirements: 22.1, 22.4, 23.1, 23.2, 23.3, 23.4, 23.5_

  - [ ]* 2.11 Write property test for ShoppingListItem state management
    - **Property 20: Gestión de estado de items de compras**
    - **Validates: Requirements 23.2, 23.3, 23.4, 23.5**

  - [ ] 2.12 Create Invitation entity
    - Implement Invitation entity with Id, TenantId, Email, Role, Token, ExpiresAt, IsAccepted, CreatedAt
    - Add IsValid and Accept methods
    - Add validation for 7-day expiration
    - _Requirements: 4.1, 4.2, 4.7, 4.8, 4.9_

  - [ ] 2.13 Create MenuSchedule entity
    - Implement MenuSchedule entity with Id, TenantId, ExecutionDay, WeeksToCreate, TemplateWeekMenuId, IsActive
    - Add Activate, Deactivate, Update methods
    - _Requirements: 17.1, 17.2, 17.3, 17.4, 17.10, 17.11, 17.12_

  - [ ] 2.14 Create NotificationConfig entity
    - Implement NotificationConfig entity with Id, UserId, TenantId, Type, DayOfWeek, TimeOfDay, Channels, IsActive
    - Add Activate, Deactivate, Update methods
    - _Requirements: 18.1, 18.2, 18.3, 18.4, 18.9, 18.10, 19.1, 19.2, 19.3, 19.4, 19.11, 19.12_
  - [ ] 2.15 Create MenuRule entity with rule system
    - Implement MenuRule entity with Id, TenantId, Name, Type, IsActive, Configuration, Priority, CreatedAt
    - Implement MenuRuleType enum with all rule types (NoRepeatRecipeInWeek, NoRepeatRecipeFromPreviousWeek, NoRepeatRecipeInDays, CopyMealBetweenDays, RepeatMealPattern, FreeDayRule, FreeMealRule, RequiredMealType, ForbiddenMealType, MinimumVariety, MaximumRepetitions)
    - Add Activate, Deactivate, UpdateConfiguration, UpdatePriority methods
    - Add JSON configuration validation per rule type
    - Add configuration examples documentation
    - _Requirements: Menu rule system_

- [ ] 3. Implement Domain Layer - Repository Interfaces
  - [ ] 3.1 Define repository interfaces for all entities
    - Create ITenantRepository with GetById, GetBySlug, GetByCustomDomain, GetTenantsForUser, SlugExists, Add, Update
    - Create IUserRepository with GetById, GetByEmail, Add, Update
    - Create IRecipeRepository with GetById, GetAll, SearchByName, GetByIngredients, GetByMealType, Add, Update, Delete
    - Create IWeekMenuRepository with GetById, GetByYearAndWeek, GetByYear, GetFavorites, Add, Update, Delete
    - Create IMenuDayRepository with GetByWeekMenuId, GetById, Add, Update, Delete
    - Create IShoppingListRepository with GetByWeekMenuId, Add, Update, Delete
    - Create IInvitationRepository with GetByToken, GetPendingByTenant, Add, Update
    - Create IMenuScheduleRepository with GetById, GetActiveSchedules, GetByTenant, Add, Update, Delete
    - Create INotificationConfigRepository with GetByUserAndTenant, GetActiveConfigsForTime, Add, Update, Delete
    - Create IMenuRuleRepository with GetActiveRulesByTenant, GetById, GetByType, GetByPriorityOrder, Add, Update, Delete
    - Create IMenuValidationService with ValidateWeekMenu, CheckRules, SuggestRecipesForSlot
    - _Requirements: 9.1, 9.2, 13.1, 13.5, 16.2, 16.3, 17.13, 23.1_

- [ ] 4. Implement Application Layer - DTOs and Commands/Queries
  - [ ] 4.1 Create DTOs for all entities
    - Create RecipeDto with MealTypes, RecipeIngredientDto
    - Create WeekMenuDto with Name and IsFavorite, MenuDayDto with MealType
    - Create ShoppingListDto with WeekMenuId, ShoppingListItemDto
    - Create TenantDto with UserRole
    - Create RecipeSearchCriteria with MealType, AIRecipeSuggestion, AIRecipeResult
    - Create MenuNotificationData, ShoppingListNotificationData
    - Create MenuRuleDto, MenuValidationResultDto, MenuRuleViolationDto, RecipeSuggestionDto
    - _Requirements: All requirements - data transfer_

  - [ ] 4.2 Create authentication commands and queries
    - Create RegisterCommand with email, password, name
    - Create LoginCommand with email, password
    - Create GetCurrentUserQuery
    - Create RegisterCommandHandler with Supabase Auth integration
    - Create LoginCommandHandler with JWT generation
    - _Requirements: 1.1, 1.2, 1.3, 1.4_

  - [ ]* 4.3 Write property test for authentication
    - **Property 1: Autenticación genera perfil y token**
    - **Validates: Requirements 1.3, 1.4**

  - [ ] 4.3 Create user profile commands
    - Create UpdateUserProfileCommand with name, photoUrl
    - Create UpdateUserProfileCommandHandler with validation
    - _Requirements: 2.2, 2.3_


  - [ ] 4.4 Create tenant management commands and queries
    - Create CreateTenantCommand with name, slug
    - Create CreateTenantCommandHandler with slug uniqueness validation and owner assignment
    - Create GetTenantsForUserQuery
    - Create UpdateTenantCommand with name, customDomain
    - Create UpdateTenantCommandHandler with domain validation
    - _Requirements: 3.1, 3.2, 3.3, 3.4, 3.5, 3.6, 5.1, 24.1, 24.2_

  - [ ]* 4.5 Write property test for tenant creation
    - **Property 3: Creador de tenant es owner**
    - **Property 4: Unicidad de slug**
    - **Property 5: Límite de tenants por plan**
    - **Validates: Requirements 3.2, 3.3, 3.4, 3.5, 3.6**

  - [ ] 4.6 Create invitation commands and queries
    - Create SendInvitationCommand with tenantId, email, role
    - Create SendInvitationCommandHandler with email validation and token generation
    - Create ValidateInvitationQuery with token
    - Create AcceptInvitationCommand with token, userId
    - Create AcceptInvitationCommandHandler with expiration and duplicate validation
    - Create GetPendingInvitationsQuery
    - _Requirements: 4.1, 4.2, 4.3, 4.4, 4.5, 4.6, 4.7, 4.8, 4.9_

  - [ ] 4.7 Create recipe management commands and queries
    - Create CreateRecipeCommand with name, description, instructions, servings, mealTypes, ingredients, tenantId
    - Create CreateRecipeCommandHandler with validation and tenant association
    - Create GetRecipesQuery with pagination, search, mealType filter, tenantId
    - Create GetRecipeByIdQuery with recipeId, tenantId
    - Create UpdateRecipeCommand with recipeId, name, description, instructions, servings, mealTypes, ingredients, tenantId
    - Create UpdateRecipeCommandHandler with validation
    - Create DeleteRecipeCommand with recipeId, tenantId
    - Create DeleteRecipeCommandHandler with cascade deletion
    - Create UploadRecipePhotoCommand with recipeId, file, tenantId
    - Create SearchRecipesByIngredientsQuery with ingredients, mealType, tenantId, useAI
    - _Requirements: 8.1, 8.2, 8.3, 8.4, 8.5, 8.6, 8.7, 9.1, 9.2, 9.3, 9.4, 9.5, 10.1, 10.2, 10.3, 10.4, 10.5, 10.6, 11.1, 11.2, 11.3, 11.4, 11.5, 20.1, 20.2, 20.4_

  - [ ]* 4.8 Write property test for recipe validation
    - **Property 9: Validación de recetas**
    - **Property 9.1: Validación de MealType en recetas**
    - **Property 10: Asociación automática de tenant_id**
    - **Property 11: Almacenamiento de fotos con ruta correcta**
    - **Property 12: Validación de pertenencia antes de eliminar**
    - **Validates: Requirements 8.3, 8.4, 8.5, 8.6, 8.7, 11.2**

  - [ ] 4.9 Create WeekMenu management commands and queries
    - Create CreateWeekMenuCommand with year, weekNumber, name, tenantId
    - Create CreateWeekMenuCommandHandler with ID generation and validation
    - Create GetWeekMenusQuery with year, favoritesOnly, tenantId
    - Create GetWeekMenuByIdQuery with weekMenuId, tenantId
    - Create UpdateWeekMenuCommand with weekMenuId, name, year, weekNumber, days (with mealTypes), tenantId
    - Create UpdateWeekMenuCommandHandler with validation for minimum 3 MenuDay records per day
    - Create ToggleWeekMenuFavoriteCommand with weekMenuId, tenantId
    - Create DeleteWeekMenuCommand with weekMenuId, tenantId
    - Create DeleteWeekMenuCommandHandler with cascade deletion
    - Create AssignRecipeToWeekMenuCommand with weekMenuId, dayOfWeek, mealType, recipeId, tenantId
    - Create RemoveRecipeFromWeekMenuCommand with weekMenuId, dayOfWeek, mealType, tenantId
    - Create CreateWeekMenuFromTemplateCommand with templateWeekMenuId, name, year, weekNumber, tenantId
    - Create CreateWeekMenuFromTemplateCommandHandler with cloning logic
    - _Requirements: 12.1, 12.2, 12.3, 12.4, 12.5, 12.6, 12.7, 13.1, 13.2, 13.3, 13.4, 13.5, 14.1, 14.2, 14.3, 14.4, 14.5, 14.6, 15.1, 15.2, 15.3, 15.4, 16.1, 16.2, 16.3, 16.4, 16.5, 16.6, 16.7, 16.8, 16.9_

  - [ ]* 4.10 Write property test for WeekMenu validation
    - **Property 14: Validación de recetas en WeekMenu**
    - **Property 15: Validación de meal types en MenuDay**
    - **Property 16: Clonación de WeekMenu desde plantilla**
    - **Validates: Requirements 12.3, 12.5, 16.4, 16.8, 16.9**

  - [ ]* 4.10 Write property test for menu validation
    - **Property 14: Validación de fecha de inicio de menú**
    - **Property 15: Validación de recetas en menú**
    - **Property 16: Clonación de menú desde plantilla**
    - **Validates: Requirements 12.3, 12.5, 16.4, 16.8, 16.9**

  - [ ] 4.11 Create shopping list commands and queries
    - Create GenerateShoppingListCommand with weekMenuId, tenantId
    - Create GenerateShoppingListCommandHandler with ingredient aggregation logic from all MenuDay recipes
    - Create GetShoppingListByWeekMenuQuery with weekMenuId, tenantId
    - Create UpdateShoppingListItemCommand with itemId, quantity, isPurchased, tenantId
    - Create AddShoppingListItemCommand with shoppingListId, ingredientName, quantity, unit, tenantId
    - Create DeleteShoppingListItemCommand with itemId, tenantId
    - _Requirements: 22.1, 22.2, 22.3, 22.4, 22.5, 22.6, 23.1, 23.2, 23.3, 23.4, 23.5, 23.6, 23.7, 23.8, 23.9_

  - [ ]* 4.12 Write property test for shopping list aggregation
    - **Property 19: Agregación de ingredientes en lista de compras**
    - **Validates: Requirements 22.1, 22.2, 22.3, 22.6**

  - [ ] 4.13 Create menu schedule commands and queries
    - Create CreateMenuScheduleCommand with tenantId, executionDay, weeksToCreate, templateWeekMenuId
    - Create CreateMenuScheduleCommandHandler with template validation
    - Create GetMenuSchedulesQuery with tenantId
    - Create UpdateMenuScheduleCommand with scheduleId, executionDay, weeksToCreate, templateWeekMenuId, isActive, tenantId
    - Create DeleteMenuScheduleCommand with scheduleId, tenantId
    - Create ExecuteMenuSchedulesCommand (for scheduler)
    - Create ExecuteMenuSchedulesCommandHandler with WeekMenu creation logic
    - _Requirements: 17.1, 17.2, 17.3, 17.4, 17.5, 17.6, 17.7, 17.8, 17.9, 17.10, 17.11, 17.12, 17.13_

  - [ ] 4.14 Create notification configuration commands and queries
    - Create GetNotificationConfigsQuery with userId, tenantId
    - Create UpdateMenuNotificationConfigCommand with userId, tenantId, dayOfWeek, timeOfDay, channels, isActive
    - Create UpdateShoppingNotificationConfigCommand with userId, tenantId, dayOfWeek, timeOfDay, channels, isActive
    - Create SendNotificationsCommand (for scheduler)
    - Create SendNotificationsCommandHandler with notification logic
    - _Requirements: 18.1, 18.2, 18.3, 18.4, 18.5, 18.6, 18.7, 18.8, 18.9, 18.10, 18.11, 18.12, 18.13, 19.1, 19.2, 19.3, 19.4, 19.5, 19.6, 19.7, 19.8, 19.9, 19.10, 19.11, 19.12, 19.13, 19.14, 19.15, 19.16_

  - [ ] 4.15 Create AI recipe search commands
    - Create SearchRecipesWithAICommand with criteria (mealType, dietaryRestrictions, desiredIngredients, excludedIngredients, difficultyLevel, maxPreparationTime)
    - Create SearchRecipesWithAICommandHandler with Groq API integration
    - Create SaveAIRecipesCommand with recipes (including mealTypes), tenantId
    - Create SaveAIRecipesCommandHandler with mealTypes validation
    - _Requirements: 20.3, 20.5, 20.6, 20.12, 20.13, 20.14, 21.1, 21.2, 21.3, 21.4, 21.5, 21.6, 21.7, 21.8, 21.9, 21.10, 21.11, 21.12, 21.13, 21.14, 21.15, 21.16, 21.17, 21.18_
  - [ ] 4.17 Create menu rule management commands and queries
    - Create GetMenuRulesQuery with tenantId
    - Create GetMenuRuleByIdQuery with ruleId, tenantId
    - Create CreateMenuRuleCommand with name, type, configuration, priority, tenantId
    - Create CreateMenuRuleCommandHandler with configuration validation
    - Create UpdateMenuRuleCommand with ruleId, name, configuration, priority, tenantId
    - Create UpdateMenuRuleCommandHandler with validation
    - Create DeleteMenuRuleCommand with ruleId, tenantId
    - Create ActivateMenuRuleCommand with ruleId, tenantId
    - Create DeactivateMenuRuleCommand with ruleId, tenantId
    - Create ValidateWeekMenuCommand with weekMenuId, tenantId
    - Create ValidateWeekMenuCommandHandler with rule checking
    - Create SuggestRecipesForSlotCommand with tenantId, day, mealType, weekMenuId
    - Create SuggestRecipesForSlotCommandHandler with rule-based filtering
    - _Requirements: Menu rule system_

  - [ ]* 4.16 Write property test for AI recipe validation
    - **Property 17: Búsqueda de recetas por ingredientes**
    - **Property 18: Validación de respuesta de IA**
    - **Validates: Requirements 20.4, 20.7, 20.8, 21.18**
 
  - [ ]* 4.18 Write property tests for menu rule validation
    - **Property 27: Validación de reglas de menú**
    - **Property 28: Aplicación de reglas de no repetición**
    - **Property 29: Aplicación de días libres**
    - **Validates: Menu rule system**

- [ ] 5. Implement Application Layer - External Service Interfaces
  - [ ] 5.1 Define external service interfaces
    - Create IAIRecipeService with SuggestRecipesByIngredients, SearchRecipes methods
    - Create IStorageService with UploadFile, DeleteFile methods
    - Create IEmailService with SendInvitationEmail, SendMenuNotification, SendShoppingListNotification methods
    - Create IPushNotificationService with SendMenuNotification, SendShoppingListNotification methods
    - Create IAuthService with Register, Login, GetUserFromToken methods
    - _Requirements: 1.1, 1.2, 2.4, 4.3, 8.7, 10.3, 10.6, 11.4, 18.5, 18.6, 18.11, 18.12, 19.5, 19.6, 19.13, 19.14, 20.5, 21.8_

- [ ] 6. Checkpoint - Ensure Domain and Application layers compile
  - Ensure all tests pass, ask the user if questions arise.

- [ ] 7. Implement Infrastructure Layer - Database Configuration
  - [ ] 7.1 Setup EF Core DbContext and entity configurations
    - Create ApplicationDbContext with DbSets for all entities
    - Configure entity relationships and constraints
    - Configure value object conversions
    - Configure indexes on tenant_id for performance
    - _Requirements: 6.1, 29.3_

  - [ ] 7.2 Create database migration for initial schema
    - Create migration with all tables (users, tenants, user_tenants, recipes, recipe_ingredients, week_menus, menu_days, shopping_lists, shopping_list_items, invitations, menu_schedules, notification_configs)
    - Add MealType field to recipes table (integer for flags enum)
    - Add MealType field to menu_days table (integer enum: 1=Breakfast, 2=Lunch, 3=Dinner)
    - Add Name and IsFavorite fields to week_menus table
    - Add unique constraints on slug, email, token
    - Add foreign key constraints with cascade delete where appropriate
    - Add indexes on tenant_id, user_id, and frequently queried fields
    - Add menu_rules table with id, tenant_id, name, type, is_active, configuration, priority, created_at
    - _Requirements: 6.1, 6.2_

  - [ ] 7.3 Create Row Level Security policies SQL script
    - Create RLS policies for recipes table (SELECT, INSERT, UPDATE, DELETE)
    - Create RLS policies for week_menus table (SELECT, INSERT, UPDATE, DELETE)
    - Create RLS policies for menu_days table (SELECT, INSERT, UPDATE, DELETE)
    - Create RLS policies for shopping_lists table (SELECT, INSERT, UPDATE, DELETE)
    - Create RLS policies for invitations table (SELECT, INSERT)
    - Create RLS policies for menu_schedules table (SELECT, INSERT, UPDATE, DELETE)
    - Create RLS policies for notification_configs table (SELECT, INSERT, UPDATE, DELETE)
    - Create RLS policies for Supabase Storage bucket
    - Enable RLS on all tables with tenant_id
    - Create RLS policies for menu_rules table (SELECT, INSERT, UPDATE, DELETE)
    - _Requirements: 6.1, 6.2, 6.7, 26.1, 26.2, 26.3, 26.4, 26.5, 26.6_

  - [ ]* 7.4 Write property test for RLS policies
    - **Property 7: RLS en todas las tablas con tenant_id**
    - **Property 8: RLS en Storage**
    - **Property 26: Prevención de acceso entre tenants mediante RLS**
    - **Validates: Requirements 6.1, 6.2, 6.7, 26.1, 26.2, 26.3, 26.4, 26.5, 26.6, 26.7**

- [ ] 8. Implement Infrastructure Layer - Repository Implementations
  - [ ] 8.1 Implement TenantRepository with EF Core
    - Implement GetById, GetBySlug, GetByCustomDomain, GetTenantsForUser, SlugExists, Add, Update
    - Add tenant_id filtering in all queries
    - _Requirements: 3.1, 3.3, 5.1, 24.4_

  - [ ] 8.2 Implement UserRepository with EF Core
    - Implement GetById, GetByEmail, Add, Update
    - _Requirements: 1.3, 2.1_

  - [ ] 8.3 Implement RecipeRepository with EF Core
    - Implement GetById, GetAll, SearchByName, GetByIngredients, GetByMealType, Add, Update, Delete
    - Add tenant_id filtering in all queries
    - Include ingredients in queries
    - Add filtering by MealType flags
    - _Requirements: 8.5, 9.1, 9.2, 9.3, 10.4, 11.2, 20.4_

  - [ ] 8.4 Implement WeekMenuRepository with EF Core
    - Implement GetById, GetByYearAndWeek, GetByYear, GetFavorites, Add, Update, Delete
    - Add tenant_id filtering in all queries
    - Include days (MenuDay) and recipes in queries
    - _Requirements: 12.4, 17.7_

  - [ ] 8.5 Implement MenuDayRepository with EF Core
    - Implement GetByWeekMenuId, GetById, Add, Update, Delete
    - Include recipe details in queries
    - Add filtering by DayOfWeek and MealType
    - _Requirements: 12.4, 13.1, 13.5, 14.4, 15.2, 16.1_

  - [ ] 8.6 Implement ShoppingListRepository with EF Core
    - Implement GetByWeekMenuId, Add, Update, Delete
    - Add tenant_id filtering in all queries
    - Include items in queries
    - _Requirements: 22.4, 23.8_

  - [ ] 8.7 Implement InvitationRepository with EF Core
    - Implement GetByToken, GetPendingByTenant, Add, Update
    - _Requirements: 4.5, 4.6_

  - [ ] 8.8 Implement MenuScheduleRepository with EF Core
    - Implement GetById, GetActiveSchedules, GetByTenant, Add, Update, Delete
    - Add tenant_id filtering in all queries
    - Include template WeekMenu details in queries
    - _Requirements: 17.6, 17.13_

  - [ ] 8.9 Implement NotificationConfigRepository with EF Core
    - Implement GetByUserAndTenant, GetActiveConfigsForTime, Add, Update, Delete
    - Add tenant_id filtering in all queries
    - _Requirements: 18.1, 18.5, 19.1, 19.5_
  - [ ] 8.10 Implement MenuRuleRepository with EF Core
    - Implement GetActiveRulesByTenant, GetById, GetByType, GetByPriorityOrder, Add, Update, Delete
    - Add tenant_id filtering in all queries
    - Order by priority ascending in GetActiveRulesByTenant
    - Include configuration parsing
    - _Requirements: Menu rule system_
    
  - [ ] 8.11 Implement MenuValidationService
    - Implement ValidateWeekMenuAsync with rule checking
    - Implement CheckRulesAsync with priority-ordered rule application
    - Implement SuggestRecipesForSlotAsync with rule-based filtering
    - Add rule configuration parsing and validation per rule type
    - Add logic for each MenuRuleType
    - _Requirements: Menu rule system_

- [ ] 9. Implement Infrastructure Layer - External Services
  - [ ] 9.1 Implement GroqAIService for recipe generation
    - Implement SuggestRecipesByIngredients with prompt engineering
    - Implement SearchRecipes with criteria-based prompt
    - Add retry logic with exponential backoff (3 attempts)
    - Add timeout of 30 seconds per request
    - Add JSON response validation
    - Add error handling with fallback to local search
    - _Requirements: 20.3, 20.5, 20.6, 20.15, 21.8, 21.9, 21.10, 21.17, 21.18_


  - [ ] 9.2 Implement SupabaseStorageService for file management
    - Implement UploadFile with path validation (tenants/{tenant_id}/)
    - Implement DeleteFile with path validation
    - Add file size validation (max 5MB)
    - Add MIME type validation (jpeg, png, webp)
    - _Requirements: 2.4, 8.7, 10.3, 10.6, 11.4_

  - [ ]* 9.3 Write property test for storage path validation
    - **Property 11: Almacenamiento de fotos con ruta correcta**
    - **Validates: Requirements 8.7**

  - [ ] 9.4 Implement EmailService for notifications
    - Implement SendInvitationEmail with template
    - Implement SendMenuNotification with menu details
    - Implement SendShoppingListNotification with item counts
    - Configure SendGrid or Resend integration
    - _Requirements: 4.3, 18.6, 18.11, 19.6, 19.13_

  - [ ] 9.5 Implement PushNotificationService for web push
    - Implement SendMenuNotification with push payload
    - Implement SendShoppingListNotification with push payload
    - Configure Web Push API integration
    - _Requirements: 18.6, 18.12, 19.6, 19.14_

  - [ ] 9.6 Implement SupabaseAuthService for authentication
    - Implement Register with Supabase Auth
    - Implement Login with JWT generation
    - Implement GetUserFromToken with JWT validation
    - Configure JWT secret and expiration (24 hours)
    - _Requirements: 1.1, 1.2, 1.4, 1.5_

  - [ ]* 9.7 Write property test for JWT validation
    - **Property 2: Validación de tokens en requests protegidos**
    - **Validates: Requirements 1.5, 1.6**

- [ ] 10. Checkpoint - Ensure Infrastructure layer integrates correctly
  - Ensure all tests pass, ask the user if questions arise.

- [ ] 11. Implement WebAPI Layer - Middleware and Filters
  - [ ] 11.1 Create TenantExtractionMiddleware
    - Extract tenant_id from slug in URL path
    - Query database to resolve slug to tenant_id
    - Store tenant_id in HttpContext for downstream use
    - Handle custom domain resolution for premium tenants
    - _Requirements: 6.3, 6.4, 24.4, 25.1_

  - [ ] 11.2 Create AuthenticationMiddleware
    - Extract JWT token from Authorization header
    - Validate JWT token signature and expiration
    - Extract user_id from token claims
    - Store user_id in HttpContext
    - Return 401 Unauthorized for invalid/expired tokens
    - _Requirements: 1.5, 1.6, 25.2_

  - [ ]* 11.3 Write property test for authentication middleware
    - **Property 2: Validación de tokens en requests protegidos**
    - **Validates: Requirements 1.5, 1.6**

  - [ ] 11.3 Create TenantAuthorizationFilter
    - Validate user has access to tenant_id from context
    - Query user_tenants table to verify membership
    - Store user role in HttpContext
    - Return 403 Forbidden if user not member of tenant
    - _Requirements: 5.6, 5.7, 6.5, 6.6, 25.2_

  - [ ] 11.4 Create RoleAuthorizationFilter
    - Validate user role for operations requiring specific permissions
    - Check role from HttpContext
    - Return 403 Forbidden for insufficient permissions
    - _Requirements: 7.2, 7.3, 7.4, 7.5, 7.6, 7.7, 7.8, 25.3, 25.4_

  - [ ]* 11.5 Write property test for tenant isolation
    - **Property 6: Aislamiento multi-tenant en operaciones**
    - **Property 21: Autorización basada en roles**
    - **Validates: Requirements 6.3, 6.4, 6.5, 6.6, 25.1, 25.2, 25.3, 25.4, 25.5**

  - [ ] 11.6 Create ExceptionHandlingMiddleware
    - Catch all unhandled exceptions
    - Map domain exceptions to appropriate HTTP status codes
    - Return consistent error response format with code, message, details, timestamp, traceId
    - Log errors with sufficient context for debugging
    - Mask sensitive information in error responses
    - _Requirements: 27.1, 27.2, 27.3, 27.4, 27.5, 27.6, 27.7_

  - [ ]* 11.7 Write property test for error handling
    - **Property 24: Códigos HTTP apropiados para errores**
    - **Property 25: Logging de errores internos**
    - **Validates: Requirements 27.1, 27.2, 27.3, 27.4, 27.5, 27.6, 27.7**

  - [ ] 11.8 Create input validation and sanitization filters
    - Validate all user inputs against expected formats
    - Sanitize inputs to prevent XSS and injection attacks
    - Return 400 Bad Request for validation failures
    - _Requirements: 25.6, 25.7_

  - [ ]* 11.9 Write property test for security validations
    - **Property 22: Prevención de inyección SQL**
    - **Property 23: Sanitización de entradas**
    - **Validates: Requirements 25.6, 25.7**

- [ ] 12. Implement WebAPI Layer - Controllers
  - [ ] 12.1 Create AuthController
    - POST /api/auth/register endpoint with RegisterCommand
    - POST /api/auth/login endpoint with LoginCommand
    - GET /api/auth/me endpoint with GetCurrentUserQuery
    - Add input validation
    - _Requirements: 1.1, 1.2, 1.3, 1.4_

  - [ ] 12.2 Create UsersController
    - GET /api/users/profile endpoint
    - PUT /api/users/profile endpoint with UpdateUserProfileCommand
    - POST /api/users/profile/photo endpoint with file upload
    - Add authentication requirement
    - _Requirements: 2.1, 2.2, 2.3, 2.4_

  - [ ] 12.3 Create TenantsController
    - GET /api/tenants endpoint with GetTenantsForUserQuery
    - POST /api/tenants endpoint with CreateTenantCommand
    - PUT /api/{tenant}/settings endpoint with UpdateTenantCommand
    - Add authentication and authorization
    - _Requirements: 3.1, 3.2, 3.5, 3.6, 5.1, 24.1_

  - [ ] 12.4 Create RecipesController
    - GET /api/{tenant}/recipes endpoint with pagination, search, and mealType filter
    - GET /api/{tenant}/recipes/{id} endpoint
    - POST /api/{tenant}/recipes endpoint with CreateRecipeCommand (including mealTypes)
    - PUT /api/{tenant}/recipes/{id} endpoint with UpdateRecipeCommand (including mealTypes)
    - DELETE /api/{tenant}/recipes/{id} endpoint with DeleteRecipeCommand
    - POST /api/{tenant}/recipes/{id}/photo endpoint with file upload
    - POST /api/{tenant}/recipes/suggest-by-ingredients endpoint with mealType filter
    - POST /api/{tenant}/recipes/search-with-ai endpoint with SearchRecipesWithAICommand
    - POST /api/{tenant}/recipes/save-ai-recipes endpoint with SaveAIRecipesCommand
    - Add tenant isolation and role-based authorization
    - _Requirements: 8.1, 8.2, 8.7, 9.1, 9.2, 9.3, 10.1, 10.2, 10.3, 11.1, 11.6, 20.1, 20.2, 20.9, 20.10, 20.11, 20.12, 21.1, 21.12, 21.13, 21.14, 21.15, 21.16_


  - [ ] 12.5 Create WeekMenusController
    - GET /api/{tenant}/week-menus endpoint with year and favoritesOnly filters
    - GET /api/{tenant}/week-menus/{id} endpoint
    - POST /api/{tenant}/week-menus endpoint with CreateWeekMenuCommand
    - PUT /api/{tenant}/week-menus/{id} endpoint with UpdateWeekMenuCommand
    - DELETE /api/{tenant}/week-menus/{id} endpoint with DeleteWeekMenuCommand
    - PUT /api/{tenant}/week-menus/{id}/favorite endpoint with ToggleWeekMenuFavoriteCommand
    - POST /api/{tenant}/week-menus/{id}/assign-recipe endpoint with AssignRecipeToWeekMenuCommand
    - DELETE /api/{tenant}/week-menus/{id}/remove-recipe endpoint with RemoveRecipeFromWeekMenuCommand
    - POST /api/{tenant}/week-menus/from-template endpoint with CreateWeekMenuFromTemplateCommand
    - Add tenant isolation and role-based authorization
    - _Requirements: 12.1, 12.2, 12.7, 13.1, 13.2, 13.5, 14.1, 14.2, 14.3, 15.1, 15.5, 16.1, 16.4, 16.5, 16.6, 16.7_

  - [ ] 12.6 Create ShoppingListsController
    - GET /api/{tenant}/shopping-lists/by-week-menu/{weekMenuId} endpoint
    - POST /api/{tenant}/shopping-lists/generate endpoint with GenerateShoppingListCommand (using weekMenuId)
    - PUT /api/{tenant}/shopping-lists/{id}/items/{itemId} endpoint with UpdateShoppingListItemCommand
    - POST /api/{tenant}/shopping-lists/{id}/items endpoint with AddShoppingListItemCommand
    - DELETE /api/{tenant}/shopping-lists/{id}/items/{itemId} endpoint with DeleteShoppingListItemCommand
    - Add tenant isolation and role-based authorization
    - _Requirements: 22.5, 23.1, 23.2, 23.3, 23.4, 23.6, 23.7, 23.9_

  - [ ] 12.7 Create InvitationsController
    - GET /api/{tenant}/invitations endpoint (owner only)
    - POST /api/{tenant}/invitations endpoint with SendInvitationCommand (owner only)
    - GET /api/invitations/validate/{token} endpoint (public)
    - POST /api/invitations/accept/{token} endpoint with AcceptInvitationCommand
    - Add owner-only authorization for sending invitations
    - _Requirements: 4.1, 4.2, 4.5, 4.6, 7.6_

  - [ ] 12.8 Create MembersController
    - GET /api/{tenant}/members endpoint (owner only)
    - PUT /api/{tenant}/members/{userId}/role endpoint (owner only)
    - DELETE /api/{tenant}/members/{userId} endpoint (owner only)
    - Add owner-only authorization
    - _Requirements: 7.7, 7.8_

  - [ ] 12.9 Create SchedulesController
    - GET /api/{tenant}/schedules endpoint
    - POST /api/{tenant}/schedules/menu-creation endpoint with CreateMenuScheduleCommand (using templateWeekMenuId)
    - PUT /api/{tenant}/schedules/{id} endpoint with UpdateMenuScheduleCommand (using templateWeekMenuId)
    - DELETE /api/{tenant}/schedules/{id} endpoint with DeleteMenuScheduleCommand
    - Add tenant isolation and role-based authorization
    - _Requirements: 17.1, 17.10, 17.11, 17.12_

  - [ ] 12.10 Create NotificationsController
    - GET /api/{tenant}/notifications/config endpoint
    - PUT /api/{tenant}/notifications/menu-config endpoint with UpdateMenuNotificationConfigCommand
    - PUT /api/{tenant}/notifications/shopping-config endpoint with UpdateShoppingNotificationConfigCommand
    - Add tenant isolation and authentication
    - _Requirements: 18.1, 18.9, 18.10, 19.1, 19.11, 19.12_

  - [ ] 12.11 Create internal SchedulerController for cron jobs
    - POST /internal/scheduler/create-menus endpoint with ExecuteMenuSchedulesCommand (creates WeekMenus)
    - POST /internal/scheduler/send-notifications endpoint with SendNotificationsCommand
    - Add service account authentication
    - _Requirements: 17.6, 18.5, 19.5_

  - [ ] 12.12 Configure Swagger/OpenAPI documentation
    - Add XML comments to controllers and DTOs
    - Configure JWT authentication in Swagger UI
    - Add examples for request/response bodies
    - _Requirements: Documentation_

  - [ ] 12.13 Create MenuRulesController
    - GET /api/{tenant}/menu-rules endpoint with GetMenuRulesQuery
    - GET /api/{tenant}/menu-rules/{id} endpoint with GetMenuRuleByIdQuery
    - POST /api/{tenant}/menu-rules endpoint with CreateMenuRuleCommand
    - PUT /api/{tenant}/menu-rules/{id} endpoint with UpdateMenuRuleCommand
    - DELETE /api/{tenant}/menu-rules/{id} endpoint with DeleteMenuRuleCommand
    - PUT /api/{tenant}/menu-rules/{id}/activate endpoint with ActivateMenuRuleCommand
    - PUT /api/{tenant}/menu-rules/{id}/deactivate endpoint with DeactivateMenuRuleCommand
    - POST /api/{tenant}/week-menus/{id}/validate endpoint with ValidateWeekMenuCommand
    - POST /api/{tenant}/week-menus/suggest-recipes endpoint with SuggestRecipesForSlotCommand
    - Add tenant isolation and role-based authorization
    - _Requirements: Menu rule system_


- [ ] 13. Implement WebAPI Layer - Configuration and Startup
  - [ ] 13.1 Configure dependency injection
    - Register all repositories with scoped lifetime
    - Register all command/query handlers with scoped lifetime
    - Register all external services with singleton lifetime
    - Register middleware and filters
    - _Requirements: All requirements - DI setup_

  - [ ] 13.2 Configure CORS policy
    - Allow requests from Vercel frontend domain
    - Configure allowed origins from configuration
    - Allow credentials for JWT cookies
    - _Requirements: 29.5_

  - [ ] 13.3 Configure JWT authentication
    - Configure JWT bearer authentication
    - Set token validation parameters (issuer, audience, secret)
    - Configure token expiration (24 hours)
    - _Requirements: 1.4, 1.5_

  - [ ] 13.4 Configure health check endpoints
    - Add /health endpoint for liveness probe
    - Add /health/ready endpoint for readiness probe
    - Check database connectivity
    - Check external service availability
    - _Requirements: 29.7_

  - [ ] 13.5 Configure logging with Serilog
    - Configure structured logging
    - Configure log levels per environment
    - Configure sensitive data masking
    - Configure log sinks (Console, Google Cloud Logging)
    - _Requirements: 27.7_

- [ ] 14. Checkpoint - Ensure Backend API is functional
  - Ensure all tests pass, ask the user if questions arise.

- [ ] 15. Implement Scheduler Service
  - [ ] 15.1 Create menu creation scheduler job
    - Query active menu schedules for current day
    - For each schedule, get template WeekMenu
    - Create new WeekMenu(s) based on weeksToCreate configuration
    - Calculate correct year and week number for new WeekMenus
    - Clone all MenuDay records from template with meal types
    - Send notifications after WeekMenu creation
    - _Requirements: 17.6, 17.7, 17.8_

  - [ ] 15.2 Create notification scheduler job
    - Query active notification configs for current day and hour
    - For menu notifications, get current week WeekMenu
    - For shopping list notifications, get current week shopping list
    - Check if shopping list is complete (skip if all purchased)
    - Send notifications via configured channels (email, push)
    - Log notification sends for auditing
    - _Requirements: 18.5, 18.6, 18.7, 18.8, 18.13, 19.5, 19.6, 19.7, 19.8, 19.15, 19.16_

  - [ ] 15.3 Configure Google Cloud Scheduler
    - Create menu-creation-scheduler job (daily at midnight)
    - Create notification-scheduler job (hourly)
    - Configure service account authentication
    - Configure retry policies
    - _Requirements: 17.6, 18.5, 19.5_


- [ ] 16. Implement Frontend - Core Setup and Configuration
  - [ ] 16.1 Setup Next.js 14+ project with App Router
    - Initialize Next.js project with TypeScript
    - Configure Tailwind CSS
    - Install and configure shadcn/ui components
    - Setup folder structure (app, components, lib, hooks)
    - _Requirements: 29.1_

  - [ ] 16.2 Configure environment variables
    - Setup NEXT_PUBLIC_API_URL for backend API
    - Setup NEXT_PUBLIC_SUPABASE_URL and NEXT_PUBLIC_SUPABASE_ANON_KEY
    - Create .env.local and .env.production files
    - _Requirements: 29.1_

  - [ ] 16.3 Create API client with fetch wrapper
    - Create apiClient utility with base URL configuration
    - Add request interceptor to inject JWT token
    - Add response interceptor for error handling
    - Add retry logic for network errors
    - _Requirements: 1.5, 27.8_

  - [ ] 16.4 Setup React Query for server state management
    - Configure QueryClient with default options
    - Create QueryClientProvider wrapper
    - Configure stale time and cache time
    - _Requirements: State management_

  - [ ] 16.5 Setup Zustand for client state management
    - Create store for active tenant
    - Create store for UI state (modals, toasts)
    - _Requirements: 5.2, 5.4_

  - [ ] 16.6 Create authentication context and hooks
    - Create AuthContext with user state
    - Create useAuth hook for authentication operations
    - Create useUser hook for current user data
    - Implement login, logout, register functions
    - Store JWT token in localStorage
    - _Requirements: 1.1, 1.2, 1.4_

- [ ] 17. Implement Frontend - Authentication Pages
  - [ ] 17.1 Create login page (app/login/page.tsx)
    - Create login form with email and password fields
    - Add form validation with Zod schema
    - Integrate with React Hook Form
    - Call login API endpoint
    - Redirect to tenant selection on success
    - Show error messages on failure
    - _Requirements: 1.2, 27.8_

  - [ ] 17.2 Create registration page (app/register/page.tsx)
    - Create registration form with name, email, password fields
    - Add form validation with Zod schema
    - Integrate with React Hook Form
    - Call register API endpoint
    - Redirect to tenant creation on success
    - Show error messages on failure
    - _Requirements: 1.1, 27.8_

  - [ ] 17.3 Create tenant selection page (app/tenants/page.tsx)
    - Fetch user's tenants from API
    - Display list of tenants with names and roles
    - Add "Create New Tenant" button
    - Redirect to selected tenant on click
    - _Requirements: 5.1, 5.2_

  - [ ] 17.4 Create tenant creation page (app/tenants/new/page.tsx)
    - Create form with tenant name and slug fields
    - Add slug auto-generation from name
    - Add form validation with Zod schema
    - Call create tenant API endpoint
    - Redirect to new tenant on success
    - Show error for duplicate slug
    - _Requirements: 3.1, 3.3, 3.4, 3.5, 3.6_

- [ ] 18. Implement Frontend - Layout and Navigation
  - [ ] 18.1 Create root layout (app/layout.tsx)
    - Setup HTML structure with providers
    - Add QueryClientProvider
    - Add AuthProvider
    - Add Toaster for notifications
    - _Requirements: UI structure_

  - [ ] 18.2 Create tenant layout (app/[tenant]/layout.tsx)
    - Extract tenant slug from URL params
    - Validate user access to tenant
    - Create header with tenant name and user menu
    - Create TenantSelector component in header
    - Create navigation sidebar
    - Redirect to login if not authenticated
    - Show 403 error if no access to tenant
    - _Requirements: 5.3, 5.4, 5.5, 5.6, 5.7_

  - [ ] 18.3 Create TenantSelector component
    - Display current tenant name
    - Show dropdown with all user's tenants
    - Allow switching between tenants
    - Redirect to new tenant URL on selection
    - _Requirements: 5.4, 5.5_

  - [ ] 18.4 Create navigation sidebar component
    - Add links to Recipes, Week Menus, Shopping Lists, Schedules, Notifications, Settings
    - Highlight active route
    - Show member management link for owners only
    - _Requirements: Navigation_

- [ ] 19. Implement Frontend - Recipe Management Pages
  - [ ] 19.1 Create recipes list page (app/[tenant]/recipes/page.tsx)
    - Fetch recipes with pagination from API
    - Display recipes in grid with name, photo, servings, meal types
    - Add search input with debounced search
    - Add meal type filter (Breakfast, Lunch, Dinner)
    - Add "Create Recipe" button
    - Add click to navigate to recipe detail
    - _Requirements: 9.1, 9.2, 9.4, 9.5_

  - [ ] 19.2 Create recipe detail page (app/[tenant]/recipes/[id]/page.tsx)
    - Fetch recipe by ID from API
    - Display recipe name, photo, description, servings, meal types
    - Display ingredients list with quantities and units
    - Display instructions
    - Add "Edit" and "Delete" buttons (member/owner only)
    - Add delete confirmation dialog
    - _Requirements: 9.3, 11.1, 11.6_

  - [ ] 19.3 Create recipe form component (RecipeForm)
    - Create form with name, description, instructions, servings, meal types (multi-select) fields
    - Add dynamic ingredient list with add/remove buttons
    - Add photo upload with preview
    - Add form validation with Zod schema (at least one meal type required)
    - Integrate with React Hook Form
    - Support create and edit modes
    - _Requirements: 8.1, 8.2, 8.3, 8.4, 10.1, 10.2_

  - [ ] 19.4 Create recipe create page (app/[tenant]/recipes/new/page.tsx)
    - Render RecipeForm in create mode
    - Call create recipe API endpoint with meal types
    - Upload photo if provided
    - Redirect to recipe detail on success
    - Show error messages on failure
    - _Requirements: 8.1, 8.2, 8.7_

  - [ ] 19.5 Create recipe edit page (app/[tenant]/recipes/[id]/edit/page.tsx)
    - Fetch recipe by ID from API
    - Render RecipeForm in edit mode with existing data (including meal types)
    - Call update recipe API endpoint
    - Upload new photo if changed
    - Redirect to recipe detail on success
    - Show error messages on failure
    - _Requirements: 10.1, 10.2, 10.3_


- [ ] 20. Implement Frontend - Week Menu Management Pages
  - [ ] 20.1 Create week menus list page (app/[tenant]/week-menus/page.tsx)
    - Fetch week menus from API
    - Display week menus in list with name, year-week, favorite indicator
    - Add "Favorites Only" filter toggle
    - Add year selector
    - Add "Create Week Menu" button
    - Add "Create from Template" button
    - Add click to navigate to week menu detail
    - _Requirements: 13.1, 13.4, 13.5_

  - [ ] 20.2 Create week menu detail page (app/[tenant]/week-menus/[id]/page.tsx)
    - Fetch week menu by ID from API
    - Display week menu name and year-week
    - Display 7-day calendar view (Monday to Sunday)
    - Display recipes assigned to each day grouped by meal type (Breakfast, Lunch, Dinner)
    - Add "Edit" and "Delete" buttons (member/owner only)
    - Add "Toggle Favorite" button
    - Add "Generate Shopping List" button
    - Add delete confirmation dialog
    - _Requirements: 13.2, 13.3, 14.3, 15.1, 15.5, 22.5_

  - [ ] 20.3 Create WeekMenuPlanner component
    - Create 7-day grid layout (Monday to Sunday)
    - Each day has 3 sections: Breakfast, Lunch, Dinner
    - Add drag-and-drop support for assigning recipes to day/meal type combinations
    - Add recipe selector sidebar with search and meal type filter
    - Allow removing recipes from day/meal type slots
    - Support create and edit modes
    - _Requirements: 12.2, 14.2_

  - [ ] 20.4 Create week menu create page (app/[tenant]/week-menus/new/page.tsx)
    - Create form with week menu name, year, and week number fields
    - Render WeekMenuPlanner component
    - Validate minimum 3 MenuDay records per day (one per meal type)
    - Call create week menu API endpoint
    - Redirect to week menu detail on success
    - Show error messages on failure
    - _Requirements: 12.1, 12.2, 12.3, 12.7_

  - [ ] 20.5 Create week menu edit page (app/[tenant]/week-menus/[id]/edit/page.tsx)
    - Fetch week menu by ID from API
    - Render form with existing week menu data
    - Render WeekMenuPlanner with existing assignments (including meal types)
    - Call update week menu API endpoint
    - Redirect to week menu detail on success
    - Show error messages on failure
    - _Requirements: 14.1, 14.2_

  - [ ] 20.6 Create week menu template selector page (app/[tenant]/week-menus/from-template/page.tsx)
    - Fetch favorite week menus from API
    - Fetch recent week menus from API
    - Display week menus in two sections: Favorites and Recent
    - Show week menu preview with all meal types on selection
    - Add form for new week menu name, year, and week number
    - Allow editing recipe assignments before saving
    - Call create week menu from template API endpoint
    - Redirect to new week menu on success
    - _Requirements: 16.1, 16.2, 16.3, 16.4, 16.5, 16.6, 16.7_
 - [ ] 20.7 Create menu rules management page (app/[tenant]/menu-rules/page.tsx)
    - Fetch menu rules from API
    - Display list of rules with name, type, active status, priority
    - Add "Create Rule" button
    - Add edit, delete, activate/deactivate buttons for each rule
    - Show rule configuration in readable format
    - Add drag-and-drop for priority reordering
    - _Requirements: Menu rule system_
    
  - [ ] 20.8 Create menu rule form component (MenuRuleForm)
    - Create form with name, type selector, priority fields
    - Dynamic configuration form based on selected rule type
    - Add form validation with Zod schema
    - Support create and edit modes
    - Show examples and help text for each rule type
    - Preview how rule affects menu planning
    - _Requirements: Menu rule system_
    
  - [ ] 20.9 Integrate menu rule validation in WeekMenuPlanner
    - Call validate API when assigning recipes
    - Show violations as warnings/errors
    - Highlight slots that violate rules
    - Show recipe suggestions based on active rules
    - Allow override with confirmation for warnings
    - _Requirements: Menu rule system_
- [ ] 21. Implement Frontend - Shopping List Pages
  - [ ] 21.1 Create shopping list page (app/[tenant]/shopping-lists/[weekMenuId]/page.tsx)
    - Fetch shopping list by week menu ID from API
    - Display items grouped by ingredient name
    - Add checkbox for each item to mark as purchased
    - Add quantity edit inline
    - Add "Add Item" button
    - Add delete button for each item
    - Show total items and purchased count
    - _Requirements: 23.1, 23.2, 23.3, 23.4, 23.6, 23.7_

  - [ ] 21.2 Create shopping list generation flow
    - Add "Generate Shopping List" button on week menu detail page
    - Call generate shopping list API endpoint with weekMenuId
    - Show loading state during generation
    - Redirect to shopping list page on success
    - Show aggregated ingredients from all MenuDay recipes with summed quantities
    - _Requirements: 22.1, 22.2, 22.3, 22.5, 22.6_

- [ ] 22. Implement Frontend - AI Recipe Features
  - [ ] 22.1 Create recipe suggestions by ingredients page (app/[tenant]/recipes/suggest/page.tsx)
    - Create ingredient selector with multi-select
    - Add toggle for "Use AI" vs "Search Existing"
    - Call suggest recipes API endpoint
    - Display suggestions ordered by match count
    - Show matching ingredients for each suggestion
    - Allow selecting multiple suggestions
    - Add "Create Menu from Suggestions" button
    - Add "Save AI Recipes" button (if AI generated)
    - _Requirements: 20.1, 20.2, 20.3, 20.4, 20.7, 20.8, 20.9, 20.10, 20.11, 20.12, 20.13, 20.14, 20.15_

  - [ ] 22.2 Create AI recipe search page (app/[tenant]/recipes/search-ai/page.tsx)
    - Create form with meal type dropdown
    - Add dietary restrictions multi-select
    - Add desired ingredients input
    - Add excluded ingredients input
    - Add difficulty level dropdown
    - Add max preparation time input
    - Call search recipes with AI API endpoint
    - Display generated recipes with full details
    - Allow selecting recipes to save
    - Add "Save Selected Recipes" button
    - Add "Add to Menu" button for saved recipes
    - Show error message if AI service fails
    - _Requirements: 21.1, 21.2, 21.3, 21.4, 21.5, 21.6, 21.7, 21.8, 21.9, 21.10, 21.11, 21.12, 21.13, 21.14, 21.15, 21.16, 21.17_

- [ ] 23. Implement Frontend - Scheduling and Notifications
  - [ ] 23.1 Create menu schedules page (app/[tenant]/schedules/page.tsx)
    - Fetch menu schedules from API
    - Display list of schedules with execution day, weeks to create, template menu
    - Add "Create Schedule" button
    - Add edit and delete buttons for each schedule
    - Add active/inactive toggle
    - _Requirements: 17.1, 17.10, 17.11, 17.12_

  - [ ] 23.2 Create schedule form component (ScheduleForm)
    - Create form with execution day dropdown
    - Add weeks to create selector (1 or 2)
    - Add template week menu selector (favorites and recent)
    - Add active toggle
    - Add form validation with Zod schema
    - Support create and edit modes
    - _Requirements: 17.2, 17.3, 17.4, 17.10_

  - [ ] 23.3 Create notification settings page (app/[tenant]/notifications/page.tsx)
    - Fetch notification configs from API
    - Create section for menu notifications
    - Create section for shopping list notifications
    - Add day of week selector for each
    - Add time of day picker for each
    - Add channel checkboxes (Email, Push) for each
    - Add active toggle for each
    - Call update notification config API endpoints
    - Show success message on save
    - _Requirements: 18.1, 18.2, 18.3, 18.4, 18.9, 18.10, 18.11, 18.12, 19.1, 19.2, 19.3, 19.4, 19.11, 19.12, 19.13, 19.14_


- [ ] 24. Implement Frontend - Member Management
  - [ ] 24.1 Create invitations page (app/[tenant]/invitations/page.tsx) (owner only)
    - Fetch pending invitations from API
    - Display list of invitations with email, role, expiration date
    - Add "Send Invitation" button
    - Show invitation status (pending, accepted, expired)
    - _Requirements: 4.1, 7.6_

  - [ ] 24.2 Create invitation form component (InvitationForm)
    - Create form with email and role fields
    - Add email validation
    - Add role dropdown (member, viewer)
    - Call send invitation API endpoint
    - Show success message with invitation link
    - _Requirements: 4.1, 4.2_

  - [ ] 24.3 Create invitation acceptance page (app/invitations/accept/[token]/page.tsx)
    - Extract token from URL
    - Call validate invitation API endpoint
    - Display tenant name and role
    - Add "Accept Invitation" button
    - Require authentication before accepting
    - Call accept invitation API endpoint
    - Redirect to tenant on success
    - Show error for expired or invalid tokens
    - _Requirements: 4.5, 4.6, 4.7, 4.8, 4.9_

  - [ ] 24.4 Create members management page (app/[tenant]/members/page.tsx) (owner only)
    - Fetch members from API
    - Display list of members with name, email, role
    - Add role change dropdown for each member (owner only)
    - Add remove button for each member (owner only)
    - Add confirmation dialog for member removal
    - _Requirements: 7.7, 7.8_

- [ ] 25. Implement Frontend - Settings and Profile
  - [ ] 25.1 Create user profile page (app/profile/page.tsx)
    - Fetch current user from API
    - Display user name, email, photo
    - Add "Edit Profile" button
    - _Requirements: 2.1_

  - [ ] 25.2 Create profile edit page (app/profile/edit/page.tsx)
    - Create form with name and photo upload fields
    - Add form validation with Zod schema
    - Call update profile API endpoint
    - Upload photo if changed
    - Redirect to profile on success
    - _Requirements: 2.2, 2.3, 2.4_

  - [ ] 25.3 Create tenant settings page (app/[tenant]/settings/page.tsx) (owner only)
    - Fetch tenant from API
    - Display tenant name, slug, plan
    - Add form to update tenant name
    - Add form to set custom domain (premium only)
    - Call update tenant API endpoint
    - Show success message on save
    - _Requirements: 24.1, 24.2, 24.3_

- [ ] 26. Checkpoint - Ensure Frontend is functional
  - Ensure all tests pass, ask the user if questions arise.

- [ ] 27. Implement Testing - Property-Based Tests
  - [ ]* 27.1 Setup property-based testing framework
    - Install FsCheck or CsCheck for .NET backend
    - Install fast-check for TypeScript frontend
    - Configure test runners with 100 iterations minimum
    - Configure shrinking and reproducible seeds
    - _Requirements: 28.6_

  - [ ]* 27.2 Write property tests for authentication
    - Property 1: Autenticación genera perfil y token
    - Property 2: Validación de tokens en requests protegidos
    - _Requirements: 1.3, 1.4, 1.5, 1.6_

  - [ ]* 27.3 Write property tests for tenant management
    - Property 3: Creador de tenant es owner
    - Property 4: Unicidad de slug
    - Property 5: Límite de tenants por plan
    - _Requirements: 3.2, 3.3, 3.4, 3.5, 3.6_

  - [ ]* 27.4 Write property tests for multi-tenant isolation
    - Property 6: Aislamiento multi-tenant en operaciones
    - Property 7: RLS en todas las tablas con tenant_id
    - Property 8: RLS en Storage
    - Property 26: Prevención de acceso entre tenants mediante RLS
    - _Requirements: 6.1, 6.2, 6.3, 6.4, 6.5, 6.6, 6.7, 25.1, 25.2, 25.5, 26.1, 26.2, 26.3, 26.4, 26.5, 26.6, 26.7_

  - [ ]* 27.5 Write property tests for recipe management
    - Property 9: Validación de recetas
    - Property 9.1: Validación de MealType en recetas
    - Property 10: Asociación automática de tenant_id
    - Property 11: Almacenamiento de fotos con ruta correcta
    - Property 12: Validación de pertenencia antes de eliminar
    - Property 13: Eliminación en cascada de recetas
    - _Requirements: 8.3, 8.4, 8.5, 8.6, 8.7, 11.2, 11.3, 11.4, 11.5, 12.4, 12.6, 22.4, 23.8_

  - [ ]* 27.6 Write property tests for week menu management
    - Property 14: Validación de recetas en WeekMenu
    - Property 15: Validación de meal types en MenuDay
    - Property 16: Clonación de WeekMenu desde plantilla
    - _Requirements: 12.3, 12.5, 16.4, 16.8, 16.9_

  - [ ]* 27.7 Write property tests for AI integration
    - Property 17: Búsqueda de recetas por ingredientes
    - Property 18: Validación de respuesta de IA
    - _Requirements: 20.4, 20.7, 20.8, 21.18_

  - [ ]* 27.8 Write property tests for shopping lists
    - Property 19: Agregación de ingredientes en lista de compras
    - Property 20: Gestión de estado de items de compras
    - _Requirements: 22.1, 22.2, 22.3, 22.6, 23.2, 23.3, 23.4, 23.5_

  - [ ]* 27.9 Write property tests for authorization
    - Property 21: Autorización basada en roles
    - _Requirements: 25.3, 25.4_

  - [ ]* 27.10 Write property tests for security
    - Property 22: Prevención de inyección SQL
    - Property 23: Sanitización de entradas
    - _Requirements: 25.6, 25.7_

  - [ ]* 27.11 Write property tests for error handling
    - Property 24: Códigos HTTP apropiados para errores
    - Property 25: Logging de errores internos
    - _Requirements: 27.1, 27.2, 27.3, 27.4, 27.5, 27.6, 27.7_

- [ ] 28. Implement Testing - Integration Tests
  - [ ]* 28.1 Write integration test for registration to shopping list flow
    - Test: Register → Create tenant → Create recipe → Create menu → Generate shopping list
    - Verify data persistence at each step
    - Verify tenant isolation throughout
    - _Requirements: 28.1_

  - [ ]* 28.2 Write integration test for AI recipe search flow
    - Test: Login → Select tenant → Search recipes with AI → Save recipe → Add to menu
    - Verify AI service integration
    - Verify recipe saved with correct tenant_id
    - _Requirements: 28.1_

  - [ ]* 28.3 Write integration test for invitation flow
    - Test: Owner invites member → Member accepts → Member creates recipe
    - Verify invitation email sent
    - Verify member has correct role
    - Verify member can access tenant data
    - _Requirements: 28.1_

  - [ ]* 28.4 Write integration test for menu scheduling flow
    - Test: Configure schedule → Scheduler executes → Menu created automatically
    - Verify menu created with correct dates
    - Verify notification sent
    - _Requirements: 28.1_

  - [ ]* 28.5 Write integration test for notification flow
    - Test: Configure notifications → Scheduler executes → Notification sent
    - Verify email sent for email channel
    - Verify push notification sent for push channel
    - _Requirements: 28.1_

  - [ ]* 28.6 Write integration test for tenant isolation
    - Test: User A creates recipe in Tenant 1 → User B (Tenant 2) cannot access
    - Verify 403 or 404 response
    - Verify RLS prevents database access
    - _Requirements: 28.1, 28.2_

  - [ ]* 28.7 Write integration test for storage isolation
    - Test: User A uploads photo in Tenant 1 → User B (Tenant 2) cannot access
    - Verify storage RLS policies work
    - Verify path validation prevents access
    - _Requirements: 28.3, 28.4_


- [ ] 29. Implement Deployment Configuration
  - [ ] 29.1 Create Dockerfile for backend
    - Create multi-stage Dockerfile with .NET 8 SDK and runtime
    - Configure build and publish steps
    - Set working directory and entry point
    - Expose ports 80 and 443
    - _Requirements: 29.2_

  - [ ] 29.2 Create Google Cloud Run configuration
    - Create cloudbuild.yaml for CI/CD
    - Configure container image build and push to GCR
    - Configure Cloud Run service with auto-scaling (min 2, max 10)
    - Configure environment variables from Secret Manager
    - Configure health check endpoints
    - Configure resource limits (512Mi memory, 1 CPU)
    - _Requirements: 29.2, 29.7_

  - [ ] 29.3 Create Google Cloud Scheduler configuration
    - Create menu-creation-scheduler job (daily at midnight)
    - Create notification-scheduler job (hourly)
    - Configure service account authentication
    - Configure retry policies
    - _Requirements: 17.6, 18.5, 19.5_

  - [ ] 29.4 Configure Vercel deployment for frontend
    - Create vercel.json with build configuration
    - Configure environment variables
    - Configure custom domain (if applicable)
    - Configure redirects and rewrites
    - _Requirements: 29.1_

  - [ ] 29.5 Create database migration scripts
    - Create initial migration with all tables
    - Create RLS policies SQL script
    - Create indexes SQL script
    - Create seed data script for development
    - _Requirements: 29.3_

  - [ ] 29.6 Configure Supabase project
    - Create Supabase project
    - Run database migrations
    - Apply RLS policies
    - Create storage bucket with policies
    - Configure authentication settings
    - _Requirements: 29.3, 29.4_

  - [ ] 29.7 Setup monitoring and logging
    - Configure Serilog for structured logging
    - Configure Google Cloud Logging integration
    - Configure application metrics with Prometheus
    - Create monitoring dashboards
    - Configure alerting rules
    - _Requirements: Monitoring_

  - [ ] 29.8 Create CI/CD pipeline with GitHub Actions
    - Create workflow for backend tests and deployment
    - Create workflow for frontend tests and deployment
    - Configure test stages (unit, property, integration)
    - Configure security scanning with Snyk
    - Configure deployment to staging and production
    - Configure quality gates (90% code coverage)
    - _Requirements: 28.5, 28.6_

  - [ ] 29.9 Create environment configuration files
    - Create appsettings.Development.json for backend
    - Create appsettings.Production.json for backend
    - Create .env.local for frontend development
    - Create .env.production for frontend production
    - Document all required environment variables
    - _Requirements: 29.1, 29.2_

  - [ ] 29.10 Configure CORS and security headers
    - Configure CORS policy in backend to allow frontend domain
    - Configure HTTPS redirect
    - Configure HSTS headers
    - Configure Content Security Policy
    - Configure rate limiting
    - _Requirements: 29.5, 29.6_

- [ ] 30. Final Integration and Testing
  - [ ] 30.1 Run end-to-end smoke tests
    - Test authentication flow (register, login)
    - Test tenant creation and selection
    - Test recipe CRUD operations
    - Test menu CRUD operations
    - Test shopping list generation
    - Test AI recipe search
    - Test invitation flow
    - Test scheduling configuration
    - Test notification configuration
    - _Requirements: All requirements_

  - [ ]* 30.2 Run performance tests
    - Test with 100 concurrent users
    - Verify response time < 500ms for 95% of requests
    - Test database connection pooling
    - Test cache hit rates
    - _Requirements: Performance_

  - [ ]* 30.3 Run security penetration tests
    - Test tenant isolation with malicious requests
    - Test SQL injection attempts
    - Test XSS attempts
    - Test CSRF protection
    - Test authentication bypass attempts
    - _Requirements: 25.6, 25.7, 28.1, 28.2, 28.3, 28.4_

  - [ ] 30.4 Verify deployment configuration
    - Verify backend deployed to Google Cloud Run
    - Verify frontend deployed to Vercel
    - Verify database migrations applied
    - Verify RLS policies active
    - Verify storage bucket configured
    - Verify scheduler jobs configured
    - Verify monitoring and logging active
    - _Requirements: 29.1, 29.2, 29.3, 29.4, 29.7_

  - [ ] 30.5 Create deployment documentation
    - Document deployment process
    - Document environment variables
    - Document database schema
    - Document API endpoints
    - Document troubleshooting guide
    - _Requirements: Documentation_

- [ ] 31. Final checkpoint - System ready for production
  - Ensure all tests pass, ask the user if questions arise.

## Notes

- Tasks marked with `*` are optional and can be skipped for faster MVP
- Each task references specific requirements for traceability
- Checkpoints ensure incremental validation at major milestones
- Property tests validate universal correctness properties (26 properties total)
- Integration tests validate end-to-end flows across components
- Backend uses C# with .NET 8+ and hexagonal architecture
- Frontend uses TypeScript with Next.js 14+ and App Router
- Database uses PostgreSQL with Row Level Security for multi-tenant isolation
- AI integration uses Groq API for recipe generation
- Scheduler uses Google Cloud Scheduler for automated tasks
- Deployment uses Google Cloud Run for backend and Vercel for frontend
