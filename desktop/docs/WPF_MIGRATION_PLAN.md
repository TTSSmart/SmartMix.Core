# Перенос WPF-стека SmartMix на .NET 8

Документ описывает анализ legacy WPF-приложений, целевую архитектуру и пошаговый план
переноса. Старый код (`E:\Projects\SmartMix_API_DEV2\Client`, `BSU.Controls` и т.д.)
не изменяется — перенос выполняется в `SmartMix.Core\desktop`.

## 1. Что именно переносится

В решении `SmartMix_API.sln` WPF-часть представлена не одним приложением, а платформой:

| Проект | Тип | Файлов / строк | Роль |
|---|---|---|---|
| `Client` | WPF exe | 22 / ~8 900 | АРМ оператора (главное приложение, мнемосхема) |
| `Dispatcher` | WPF exe | 10 / ~2 500 | АРМ диспетчера |
| `LaboratoryAssistant` | WPF exe | 9 / ~1 700 | АРМ лаборанта |
| `PanelConfigurator` | WPF exe | 14 / ~2 500 | Конфигуратор панелей |
| `ServerConfigurator` | WPF exe | 14 / ~1 200 | Настройка сервера / ПЛК |
| `BSU.Controls` | WPF library | 954 / ~91 300 | Вся библиотека экранных форм и мнемосхемы |
| `BSU.UI.Base` | WPF library | 42 / ~4 400 | Базовые окна, MVVM, поведения, шейдеры |
| `BSU.Resources` | Resource library | ~53 МБ | Скины, стили, изображения |
| `BSU.Shared` | library | 4 / ~100 | Настройки оформления |
| `BSU.Utils` | library | 60 / ~4 400 | Расширения, WMI, WinAPI, кэш, сериализация |
| `BSU.API` | library | 200 / ~18 100 | Модели данных, DTO, WCF-контракты |
| `BSU.Mechanisms` | library | 57 / ~2 100 | Доменные механизмы (не UI) |
| `TTS.PlcVars` | library | 2 / ~900 | Имена/адреса переменных ПЛК |
| `TTS.SmartMix.Configuration[.Client]` | library | 37 / ~2 000 | Конфигурация линии/клиента |
| `TTS.SmartMix.Export` | library | 45 / ~7 600 | Excel/PDF-отчёты |
| `TTS.Logger` | library | 10 / ~660 | Логирование |
| `Telegram\SmartTelegram.Host` | library | 25 / ~1 300 | Telegram-клиент |

Итого только UI-кода: ~110 000 строк C# и ~250 XAML-файлов. Поэтому «переписать с нуля»
нереалистично: перенос выполняется как **retarget + постепенная замена транспорта и MVVM**.

## 2. Ключевые архитектурные находки

### 2.1. Транспорт — WCF duplex, а не REST

`Client` подключается к серверу через `NetTcpBinding` и duplex-callback:

- `BSU.API\Communication\Connector.cs` — `DuplexChannelFactory<TChannel>`, `NetTcpBinding`,
  `ReceiveTimeout = TimeSpan.MaxValue`;
- `BSU.API\Communication\IDataService.cs` — ~1 457 строк контракта;
- `Client\DataServiceCallback.cs` — ~2 083 строки обработчиков серверных событий
  (обновление регистров, аварии, заявки, лицензия, потеря связи и т.д.).

Это главный барьер: на .NET 8 WCF-клиент существует только частично
(`System.ServiceModel.Primitives/NetTcp/Duplex`), а новый сервер `SmartMix.Core.API` — REST.
Целевая замена — **HTTP REST + SignalR** для событий, с фасадом `IDataService` на клиенте,
чтобы не переписывать 2 000 строк callback-логики за один шаг.

### 2.2. MVVM — MvvmLight 5.2 (мёртвый пакет)

MvvmLight не поддерживает .NET 8. Фактически используется небольшое подмножество API:

- `ViewModelBase`, `ObservableObject`, `RaisePropertyChanged`, `Set`;
- `RelayCommand` / `RelayCommand<T>` (92 файла);
- `EventToCommand` (21 XAML-файл);
- `DispatcherHelper` (45 файлов);
- `SimpleIoc` (1 файл, только `ServerConfigurator`);
- `Messenger` — **не используется** (0 файлов).

Решение: проект `SmartMix.Desktop.Compat` с типами в исходных namespace
(`GalaSoft.MvvmLight.*`). Это позволяет компилировать старый код без массовых правок.
В дальнейшем Compat заменяется на `CommunityToolkit.Mvvm` по модулям.

### 2.3. Поведения — System.Windows.Interactivity

Используется старый namespace `http://schemas.microsoft.com/expression/2010/interactivity`
(26 XAML-файлов, 4 файла C#). На .NET 8 заменяется на `Microsoft.Xaml.Behaviors.Wpf`.
Так как XAML копируется, namespace переписывается механически при переносе.

### 2.4. Сторонние зависимости

| Legacy | Судьба в .NET 8 |
|---|---|
| Autofac 6.4 | работает, но в новом коде — `Microsoft.Extensions.DependencyInjection` |
| OxyPlot.Wpf 2.1 | обновить до 2.2 (поддерживает .NET 8) |
| Xceed.Wpf.Toolkit 2.9 | `Extended.Wpf.Toolkit` 4.x (проверить API `IntegerUpDown` и стили) |
| ToggleSwitch 1.2 | заменить на собственный стиль/контрол |
| NHotkey.Wpf | обновить до 3.x |
| WindowsAPICodePack 1.1 | `Microsoft-WindowsAPICodePack-Shell` (net8) или WinRT API |
| iTextSharp 5.5 | iText 7 (AGPL) или PdfSharp; влияет на `TTS.SmartMix.Export` |
| ZXing.Net 0.16 | работает (netstandard2.0) |
| System.Management | NuGet `System.Management` (Windows-only) |
| System.Runtime.Caching | NuGet `System.Runtime.Caching` |
| Pixel shaders (`.fx/.ps`) | WPF `ShaderEffect` работает на .NET 8; проверить на RDP/виртуалках |
| `SmartWeb.SDK` | внешняя net48-сборка; используется в `BSU.API` (метрики) — заменить на HTTP |

### 2.5. Ресурсы и pack URI

XAML ссылается на сборки по именам: `pack://application:,,,/BSU.Controls;component/...`,
`/BSU.UI.Base;component/...`, `/SmartMix;component/...`. Поэтому в новых проектах
**сохраняются старые AssemblyName** (`BSU.Controls`, `BSU.UI.Base`, `SmartMix` и т.д.),
хотя имена проектов новые (`SmartMix.Desktop.Controls` и т.п.). Это избавляет от правки
сотен pack URI.

### 2.6. Прочие особенности

- `BSU.Utils` содержит WMI (`FingerPrint`), WinAPI (taskbar, screen capture), `System.Drawing`,
  `System.Runtime.Caching` — всё переносимо на net8.0-windows с пакетами.
- Часть исходников сохранена в CP1251 без BOM. При копировании выполняется конвертация
  в UTF-8 с BOM, иначе Roslyn испортит русские строковые литералы.
- `BSU.Controls` — 91k строк, но модульная: мнемосхема (19k), настройки (11k),
  рецепты (9k), отчёты (8.5k), заявки (5k).
- `BSU.API` — это одновременно POCO-модели, DTO и WCF-контракты. Модели нужны UI,
  WCF-контракты — нет.

## 3. Целевая структура

```
SmartMix.Core/desktop/
  SmartMix.Desktop.sln
  Directory.Build.props
  docs/WPF_MIGRATION_PLAN.md
  src/
    SmartMix.Desktop.Compat/        # GalaSoft.MvvmLight.* shim (assembly SmartMix.Desktop.Compat)
    SmartMix.Desktop.Utils/         # BSU.Utils            -> assembly BSU.Utils
    SmartMix.Desktop.Shared/        # BSU.Shared           -> assembly BSU.Shared
    SmartMix.Desktop.UI.Base/       # BSU.UI.Base          -> assembly BSU.UI.Base
    SmartMix.Desktop.Resources/     # BSU.Resources        -> assembly BSU.Resources
    SmartMix.Desktop.Contracts/     # BSU.API (POCO/DTO)   -> assembly BSU.API
    SmartMix.Desktop.Controls/      # BSU.Controls         -> assembly BSU.Controls
    SmartMix.Desktop.ApiClient/     # новый REST-клиент SmartMix.Core.API
    SmartMix.Desktop.Realtime/      # SignalR-клиент событий
    SmartMix.Desktop.Client/        # Client               -> assembly SmartMix
  tests/
    SmartMix.Desktop.Tests/
```

## 4. Стратегия переноса

### Вариант A — «переписать на новом стеке»

Плюсы: чистая архитектура. Минусы: 110k строк UI, годы работы, потеря поведения и UX.
Не рассматривается.

### Вариант B — «retarget + замена транспорта» (выбран)

1. Копируем исходники в новое дерево, сохраняя namespace и AssemblyName.
2. Переводим csproj на SDK-style `net8.0-windows` + `UseWPF`.
3. Добавляем Compat-слой для MvvmLight и поведений.
4. Собираем библиотеки снизу вверх.
5. Заменяем WCF-транспорт на REST + SignalR за фасадом `IDataService`.
6. После стабилизации удаляем Compat и переходим на `CommunityToolkit.Mvvm`.

Это сохраняет 100% UI-кода и позволяет мигрировать функциональность вертикальными срезами.

## 5. Фазы и блоки

### Фаза 0. Анализ и фундамент (текущий блок)

- [x] Инвентаризация WPF-проектов и зависимостей.
- [x] Определены барьеры (WCF, MvvmLight, Interactivity, пакеты).
- [x] Создан `SmartMix.Desktop.sln`.
- [x] `SmartMix.Desktop.Compat` — совместимый слой MvvmLight.
- [x] `SmartMix.Desktop.Utils` — порт `BSU.Utils`.
- [x] `SmartMix.Desktop.Shared` — порт `BSU.Shared`.
- [x] `SmartMix.Desktop.UI.Base` — порт `BSU.UI.Base`.
- [ ] Проверить запуск тестового WPF-окна на .NET 8.

### Фаза 1. Контракты и транспорт

- [x] `SmartMix.Desktop.Contracts`: перенести `BSU.API\Data`, `RestObjects`, `Enums`,
      `Models`, `Helpers` (без `Communication`). Собрано: 169 файлов, assembly `BSU.API`.
      Исключено: `Communication` и `Authorize` (WCF), `DocsHelper*` и `VerifiedApiDocumentation`
      (WCF/Swagger-документация, DataContractJsonSerializer), `ApiResult.cs` (зависит от внешнего
      `SmartWeb.SDK`; переносится вместе с ApiClient на фазе 1.2). `Data\Communication` (DTO
      `UserDetails`, `AuthData`) сохранён.
- [ ] `SmartMix.Desktop.ApiClient`: `HttpClient` + `System.Net.Http.Json`, эндпоинты
      `SmartMix.Core.API` (recipes, applications, components, clients, reports, batching).
- [ ] `SmartMix.Desktop.Realtime`: SignalR-хаб для событий ПЛК/заявок/аварий.
- [ ] Фасад `IDataService` + `DataServiceCallback` → `ISmartMixEvents`:
      сохранить сигнатуры callback-методов, внутри — события SignalR.
- [ ] Временно (feature flag `UseLegacyWcf`) — WCF-адаптер к старому серверу.

### Фаза 2. Ресурсы и общая UI-инфраструктура

- [ ] `SmartMix.Desktop.Resources`: скины, изображения (53 МБ), проверить Resource build.
- [ ] Переписать XAML-namespace поведений на `Microsoft.Xaml.Behaviors`.
- [ ] Портировать `BSU.UI.Base` (готово) и проверить шейдеры/окна.

### Фаза 3. `BSU.Controls` по модулям

Порядок — от простого к сложному, каждый модуль должен компилироваться отдельно:

1. `Converters` (102 файла), `Enums`, `AttachedProperties`, `Behaviours`, `Extensions`,
   `Helpers`, `UIElements` — фундамент контролов.
2. `MimicPanel` (218 cs / 72 xaml) — мнемосхема, дозаторы, смесители, бункеры.
3. `MimicPanelUpdater` (76 cs) — обновление по регистрам.
4. `Recipes` (51/17), `RecipeInfo`, `SettingRecipeDetail`.
5. `Settings` (151/55), `ControlParams`.
6. `Applications` (34/11), `ApplicationDetails`, `ApplicationRecipeStructures`.
7. `Reports` (70/12), `Consistency`, `Events`, `Users`, `Phonebooks`, `License`.
8. `ClientWindow`, `ProductionDialog`, `MessageWindows`, `Baners`, `Workspaces`, `QR`.

Критерий готовности модуля: проект собирается, XAML компилируется, есть smoke-окно.

### Фаза 4. Приложение `Client`

- [ ] `App.xaml`, DI-контейнер, конфигурация (`appsettings.json` вместо `.config`).
- [ ] `MainWindow.xaml` (9 022 строки) + `MainViewModel` (2 249) + `Commands` (2 013).
- [ ] `DataServiceCallback` → обработчики SignalR.
- [ ] Замена WCF-вызовов на `ISmartMixApiClient`.
- [ ] Проверка лицензии, авторизация, восстановление связи.

### Фаза 5. Остальные АРМ

- [ ] `Dispatcher`: 2.5k строк, свой callback (1 084).
- [ ] `LaboratoryAssistant`: 1.7k строк.
- [ ] `PanelConfigurator`: 2.5k строк.
- [ ] `ServerConfigurator`: 1.2k строк, `SimpleIoc` → MS.DI.

### Фаза 6. Стабилизация

- [ ] Удалить Compat: `MvvmLight` → `CommunityToolkit.Mvvm` (по модулям).
- [ ] Убрать `System.Windows.Interactivity` полностью.
- [ ] Заменить `iTextSharp`, `WindowsAPICodePack`, `ToggleSwitch`.
- [ ] Нагрузочные тесты мнемосхемы (обновление регистров 10–20 Гц).
- [ ] Упаковка: self-contained / single-file, ярлыки, автообновление.

## 6. Риски

| Риск | Вероятность | Влияние | Смягчение |
|---|---|---|---|
| WCF duplex не имеет прямого аналога | Высокая | Высокое | SignalR + фасад `IDataService`; WCF-адаптер на переходный период |
| 91k строк `BSU.Controls` не собираются одним куском | Высокая | Среднее | Модульная компиляция, Compat-слой, XAML-namespace rewrite |
| Расхождение моделей `BSU.API` и `SmartMix.Core.Domain` | Высокая | Высокое | DTO-слой в `ApiClient`, маппинг на границе |
| Сторонние пакеты без .NET 8 | Средняя | Среднее | Поэтапная замена, список в §2.4 |
| Кодировка CP1251 в исходниках | Средняя | Высокое | Конвертация в UTF-8 при копировании (автоматически) |
| Шейдеры/прозрачность на RDP | Средняя | Низкое | Fallback-стили без эффектов |
| Потеря поведения при переходе на REST | Средняя | Высокое | Вертикальные срезы + приёмка оператором |

## 7. Правила переноса

1. Старые проекты не редактируются.
2. Один класс — один файл (для нового кода).
3. Namespace и AssemblyName сохраняются, чтобы не ломать XAML/pack URI.
4. Новый код — `nullable enable`, старый — `nullable disable` до отдельной чистки.
5. Каждый блок заканчивается зелёной сборкой.
6. WCF-контракты не копируются в новый код: транспорт заменяется, модели — переиспользуются.
