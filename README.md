# SmartMix.Core

Новое ядро системы управления смесительным производством SmartMix, переписанное на .NET 8 по принципам Clean Architecture. Не зависит от legacy-кода (папки вне `SmartMix.Core`).

## Архитектура

```
SmartMix.Core/
├── src/
│   ├── SmartMix.Core.Domain/          # Доменный слой (ядро бизнес-логики)
│   │   ├── Entities/                  # Сущности (Recipe, Application, Component, Client, ...)
│   │   ├── ValueObjects/              # Value Objects (MaterialWeight, Volume, Moisture, RecipeId, ...)
│   │   ├── Enums/                     # Перечисления (ComponentType, ApplicationStatus, LayerStatus, ...)
│   │   ├── Events/                    # Доменные события
│   │   ├── Interfaces/                # Доменные интерфейсы
│   │   ├── Services/                  # Доменные сервисы (RecipeCalculator, ...)
│   │   ├── Specifications/            # Спецификации
│   │   └── ValueObjects/              # Value Objects
│   ├── SmartMix.Core.Application/     # Слой приложения (use cases, DTO, интерфейсы репозиториев)
│   │   ├── UseCases/                  # Сценарии использования (Batching, Recipes, Bunkers, ...)
│   │   ├── DTOs/                      # Data Transfer Objects
│   │   ├── Interfaces/                # Интерфейсы репозиториев и сервисов
│   │   ├── Abstractions/              # Абстракции (PLC, ...)
│   │   ├── Common/                    # Общие утилиты
│   │   └── Mappers/                   # Мапперы Entity ↔ DTO
│   ├── SmartMix.Core.Infrastructure/  # Инфраструктурный слой
│   │   ├── Persistence/               # БД: репозитории (Dapper), миграции (FluentMigrator)
│   │   │   ├── Database/              # SmartMixDatabase (Npgsql), ISmartMixDatabase
│   │   │   ├── Repositories/          # Dapper-репозитории
│   │   │   ├── Migrations/            # FluentMigrator миграции
│   │   │   └── TypeHandlers/          # Dapper TypeHandlers для Value Objects
│   │   ├── Plc/                       # Клиент ПЛК (чтение/запись переменных)
│   │   ├── HostedServices/            # Фоновые службы (PLC polling, авто-старт, ...)
│   │   ├── Configuration/             # Опции (DatabaseOptions, PlcOptions, ...)
│   │   ├── Logging/                   # Логирование (Serilog)
│   │   ├── Services/                  # Инфраструктурные сервисы
│   │   └── Excel/                     # Экспорт в Excel
│   ├── SmartMix.Core.API/             # API слой (контроллеры, middleware, health checks)
│   └── SmartMix.Core.Host/            # Точка входа (Program.cs, DI-конфигурация)
├── tests/
│   ├── SmartMix.Core.Tests/           # Юнит-тесты
│   └── SmartMix.Core.IntegrationTests/# Интеграционные тесты (БД, ПЛК)
└── README.md
```

## Технологический стек

- **.NET 8** (C# 12)
- **БД**: PostgreSQL (через Npgsql + Dapper)
- **Миграции**: FluentMigrator
- **Логирование**: Serilog
- **Валидация**: Data Annotations
- **Тестирование**: xUnit + Testcontainers (планируется)

## Доменная модель (основные сущности)

| Сущность | Описание |
|---|---|
| `Recipe` | Рецепт смеси (компоненты, время смешивания, калибровка влажности, категория) |
| `RecipeComponent` | Компонент в составе рецепта (процент, целевой вес) |
| `Component` | Материал/компонент (тип, плотность, влажность, активность) |
| `Client` | Клиент (код, ИНН, адрес, телефон) |
| `Car` | Автомобиль (номер, модель, клиент, тара, объём) |
| `Product` | Продукция (слои с рецептами и объёмами) |
| `Application` | Заявка на производство (клиент, машина, объём, фазы, слои) |
| `ApplicationLayer` | Слой заявки (рецепт + объём в заявке) |
| `Bunker` | Бункер (номер, компонент, состояние) |
| `Doser`, `Mixer` | Механизмы (дозаторы, смесители) |
| `User` | Пользователь системы |
| `License` | Лицензия |
| `RecipeCategory` | Категория рецепта |
| `RecipeTimeSettings` | Настройки времени для рецепта |

## Value Objects

| Value Object | Представление | БД-тип |
|---|---|---|
| `MaterialWeight` | decimal (кг) | `numeric(18,3)` |
| `Volume` | decimal (м³) | `numeric(18,3)` |
| `Moisture` | decimal (%) | `numeric(5,2)` |
| `RecipeId` | int | `integer` |
| `MaterialId` | int | `integer` |
| `MixerNumber` | byte (1-8) | `smallint` |

## Принципы

1. **Clean Architecture**: Domain не зависит от Infrastructure/Application.
2. **Value Objects** инкапсулируют валидацию и операции.
3. **Dapper TypeHandlers** обеспечивают маппинг Value Objects ↔ БД.
4. **PostgreSQL** — единая СУБД для нового ядра.
5. **FluentMigrator** — версионирование схемы БД.
6. **Доменные события** для связи между агрегатами.

## Связь с legacy

Legacy-код (папки вне `SmartMix.Core`) остаётся нетронутым. Новое ядро развивается параллельно. Миграция данных из старой БД (MySQL/SQL Server) в PostgreSQL выполняется отдельными скриптами (в планах).

## План миграции (по шагам)

1. ✅ Value Objects + Dapper TypeHandlers
2. ✅ Связи в доменной модели (Recipe, Application, Client, Car, Product)
3. ✅ PostgreSQL-миграции (InitialSchema + AddSlice1Relations + AddPanels + AddRecipeArchives)
4. ✅ Репозитории (20+): все CRUD + Search, каждый в отдельном файле
5. ✅ Доменные сервисы: BatchingOrchestrator, RecipeCalculator, ConsumptionTracker, AlarmProcessor
6. ✅ Инфраструктурные сервисы (20+): Mechanics, Consistency, Logging, AutoStart, Integration, Stock, Reporting, Panel, Lock, Telegram, Web, Cleanup, Backup, CleaningCyclogram, SerialNumber, Notification, Settings, License, MotoHour, BatchQueue
7. ✅ Переменные ПЛК: UnifiedPlcClient с загрузкой из XML (l1.xml)
8. ✅ Интеграционные тесты (DatabaseIntegrationTests, BatchingE2ETests)
9. ✅ Архивы и история рецептов (ArchiveRecipeRepository, HistoryRecipeRepository)
10. ✅ DI-регистрации всех репозиториев и сервисов

## Запуск

```bash
cd SmartMix.Core/src/SmartMix.Core.Host
dotnet run
```

Требуется PostgreSQL и `appsettings.json` с секцией `Database`:
```json
{
  "Database": {
    "ConnectionString": "Host=localhost;Port=5432;Database=smartmix;Username=postgres;Password=postgres"
  }
}
```