# Бэклог переноса WPF-клиента SmartMix на .NET 8

Документ дополняет `WPF_MIGRATION_PLAN.md` и разбивает перенос на блоки, каждый из которых
заканчивается зелёной сборкой `SmartMix.Desktop.sln`.

## Архитектурные решения

1. **UI не зависит от серверного ядра.** `SmartMix.Desktop.*` не ссылается на
   `src\SmartMix.Core.*`. Связь только через HTTP. DTO клиента лежат в
   `SmartMix.Desktop.ApiClient\Models` и повторяют контракт `SmartMix.Core.API`.
2. **Транспорт за фасадом.** Вызовы идут через интерфейсы `I*ApiClient`. Так WCF-адаптер
   (переходный период, флаг `UseLegacyWcf`) и REST-клиент взаимозаменяемы.
3. **Результат вместо исключений на границе.** Ошибки сервера возвращаются в `ApiResponse<T>`
   (`Success`, `ErrorMessage`, `ErrorCode`), сетевые сбои — `ApiResponse<T>.Fail`.
4. **Один класс — один файл.** Новый код: `Nullable enable`, `ImplicitUsings enable`.
5. **Старые проекты не правятся.** Всё лежит в `SmartMix.Core\desktop`.

## Что уже есть в новом API (`SmartMix.Core.API`)

| Контроллер | Маршрут | Операции |
|---|---|---|
| `AuthController` | `api/v1/auth` | login, change-password |
| `BatchingController` | `api/v1/batching` | start, dose, complete, status/{mixer} |
| `BunkersController` | `api/v1/bunkers` | component, toggle, calibrate |
| `LicenseController` | `api/v1/license` | activate, validate |
| `RecipesController` | `api/v1/recipes` | create, update, get, get-all, calculate-materials |
| `ReportsController` | `api/v1/reports` | consumption, application/{id} |

## Что остаётся в legacy (`BSU.API\Communication\IRestApiService.cs`, 76 операций)

Сущности, которых **нет** в новом API: `Car`, `Client`, `Component`, `MixersSet`,
`Recipe` (Page, ByParams), `RecipeCategory`, `TimesSet`, `Application` (+ Queue/Wait/State),
`ApplicationReport`, `ExpenditureReport`, `ComponentsDosingReport`, `RecipeVolumeReport`,
`GetMixerVolume`. Для них в API сначала нужны эндпоинты (отдельная задача на стороне сервера).

## Блоки

### Фаза 1. Контракты и транспорт

- [x] **1.1** `SmartMix.Desktop.Contracts` — модели `BSU.API` без WCF (169 файлов, сборка ок).
- [x] **1.2** `SmartMix.Desktop.ApiClient`, ядро (собрано, 0 ошибок):
  - [x] проект, `HttpClient`, `System.Text.Json` (JsonSerializerDefaults.Web);
  - [x] `ApiResponse<T>` и обработка ошибок сети/HTTP (`SmartMixApiClientBase`);
  - [x] `IAuthApiClient.LoginAsync` (первый сквозной срез);
  - [x] DI-регистрация `AddSmartMixApiClient(baseAddress)`.
  - [ ] Проверка против живого сервера `SmartMix.Core.API` (не выполнена, нужен запущенный сервер).
- [ ] **1.3** `ApiClient`: `ChangePassword`, батчинг, бункеры, лицензия.
- [ ] **1.4** `ApiClient`: рецепты (create/update/get/getAll/calculate), отчёты.
- [ ] **1.5** Сервер: эндпоинты для Car, Client, Component, MixersSet, TimesSet, RecipeCategory
      (вне WPF-репозитория, в `src\SmartMix.Core.API`).
- [ ] **1.6** `ApiClient`: сущности из 1.5.
- [ ] **1.7** `SmartMix.Desktop.Realtime`: SignalR-хаб (события ПЛК, аварии, заявки).
- [ ] **1.8** Фасад `IDataService` → `ISmartMixEvents` (`DataServiceCallback` → события).
- [ ] **1.9** `UseLegacyWcf` — WCF-адаптер на переходный период (только если нужен).

### Фаза 2. Ресурсы и общая инфраструктура

- [ ] **2.1** `SmartMix.Desktop.Resources` (`BSU.Resources`, ~53 МБ, проверить сборку ресурсов).
- [ ] **2.2** XAML-namespace поведений → `Microsoft.Xaml.Behaviors.Wpf`.
- [ ] **2.3** Smoke-окно: `UI.Base` + `Resources` открываются на .NET 8.

### Фаза 3. `BSU.Controls` по модулям

Каждый модуль — отдельный блок, сборка и smoke-окно.

- [ ] **3.1** Фундамент: `Converters`, `Enums`, `AttachedProperties`, `Behaviours`, `Extensions`,
      `Helpers`, `UIElements`.
- [ ] **3.2** `MimicPanel` (мнемосхема, 218 cs / 72 xaml).
- [ ] **3.3** `MimicPanelUpdater` (76 cs).
- [ ] **3.4** `Recipes`, `RecipeInfo`, `SettingRecipeDetail`.
- [ ] **3.5** `Settings`, `ControlParams`.
- [ ] **3.6** `Applications`, `ApplicationDetails`, `ApplicationRecipeStructures`.
- [ ] **3.7** `Reports`, `Consistency`, `Events`, `Users`, `Phonebooks`, `License`.
- [ ] **3.8** `ClientWindow`, `ProductionDialog`, `MessageWindows`, `Baners`, `Workspaces`, `QR`.

### Фаза 4. Приложение `Client` (АРМ оператора)

- [ ] **4.1** `App.xaml`, DI, `appsettings.json` вместо `.config`.
- [ ] **4.2** `MainWindow` + `MainViewModel` (вертикальными срезами).
- [ ] **4.3** Обработчики `DataServiceCallback` → SignalR.
- [ ] **4.4** Замена WCF-вызовов на `ISmartMixApiClient`.
- [ ] **4.5** Лицензия, авторизация, восстановление связи.

### Фаза 5. Остальные АРМ

- [ ] **5.1** `Dispatcher` (диспетчер).
- [ ] **5.2** `LaboratoryAssistant` (лаборант).
- [ ] **5.3** `PanelConfigurator`.
- [ ] **5.4** `ServerConfigurator` (`SimpleIoc` → MS.DI).

### Фаза 6. Стабилизация

- [ ] **6.1** Удалить Compat: MvvmLight → CommunityToolkit.Mvvm по модулям.
- [ ] **6.2** Убрать `System.Windows.Interactivity`.
- [ ] **6.3** Заменить `iTextSharp`, `WindowsAPICodePack`, `ToggleSwitch`.
- [ ] **6.4** Нагрузка на мнемосхему (обновление регистров 10–20 Гц).
- [ ] **6.5** Упаковка: self-contained / single-file.

## Отложено и открыто

- `ApiResult.cs` (BSU.API) зависит от `SmartWeb.SDK` — переносится вместе с 1.2 через собственный
  тип результата, без внешней сборки.
- `DocsHelper*` и `VerifiedApiDocumentation` — не переносятся (документация WCF/Swagger на сервере).
- Legacy-контракт `IRestApiService` (76 операций) и новый API покрывают разные сущности;
  полное покрытие требует работы на стороне сервера (блок 1.5).
