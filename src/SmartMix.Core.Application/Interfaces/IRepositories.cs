using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.ValueObjects;

using SmartMix.Core.Domain.Entities.Mechanisms;
using SmartMix.Core.Domain.Enums;
using ApplicationEntity = SmartMix.Core.Domain.Entities.Application;

namespace SmartMix.Core.Application.Interfaces;

/// <summary>
/// Репозиторий заявок
/// </summary>
public interface IApplicationRepository
{
    Task<ApplicationEntity?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ApplicationEntity?> GetByIdWithLayersAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<ApplicationEntity>> GetActiveAsync(int lineNumber, CancellationToken ct = default);
    Task<IReadOnlyList<ApplicationEntity>> GetByStatusAsync(ApplicationStatus status, int lineNumber, CancellationToken ct = default);
    Task<int> CreateAsync(ApplicationEntity application, CancellationToken ct = default);
    Task UpdateAsync(ApplicationEntity application, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<ApplicationEntity?> GetNextInQueueAsync(int mixerNumber, CancellationToken ct = default);
    Task<IReadOnlyList<ApplicationEntity>> GetByClientAsync(int clientId, CancellationToken ct = default);
    Task<IReadOnlyList<ApplicationEntity>> GetByCarAsync(int carId, CancellationToken ct = default);
    Task<IReadOnlyList<ApplicationEntity>> GetCompletedAsync(int lineNumber, DateTime? from = null, DateTime? to = null, CancellationToken ct = default);
    Task<IReadOnlyList<ApplicationEntity>> SearchAsync(string term, CancellationToken ct = default);
    Task UpdatePhaseAsync(int applicationId, int phase, CancellationToken ct = default);
    Task UpdateStatusAsync(int applicationId, bool isRunning, bool isCompleted, CancellationToken ct = default);
    Task SetDeletedAsync(int applicationId, bool isDeleted, CancellationToken ct = default);
    Task SetApplicationCorrectAsync(int applicationId, int componentId, decimal correction, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий рецептов
/// </summary>
public interface IRecipeRepository
{
    Task<Recipe?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Recipe>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Recipe>> GetByCategoryAsync(int categoryId, CancellationToken ct = default);
    Task<IReadOnlyList<Recipe>> SearchAsync(string term, CancellationToken ct = default);
    Task<int> CreateAsync(Recipe recipe, CancellationToken ct = default);
    Task UpdateAsync(Recipe recipe, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
    Task SetComponentCorrectionAsync(int recipeId, int componentId, decimal correction, CancellationToken ct = default);
    Task TruncateStructureCorrectAsync(CancellationToken ct = default);
    Task SetConsiderAsync(int recipeId, bool consider, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, int>> GetMostUsedAsync(CancellationToken ct = default);
    Task<IReadOnlyList<RecipeComponent>> GetComponentsAsync(int recipeId, CancellationToken ct = default);
    Task SaveComponentsAsync(int recipeId, IEnumerable<RecipeComponent> components, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий бункеров
/// </summary>
public interface IBunkerRepository
{
    Task<Bunker?> GetByNumberAsync(int bunkerNumber, int lineNumber, CancellationToken ct = default);
    Task<IReadOnlyList<Bunker>> GetAllAsync(int lineNumber, CancellationToken ct = default);
    Task<IReadOnlyList<Bunker>> GetActiveAsync(int lineNumber, CancellationToken ct = default);
    Task<IReadOnlyList<Bunker>> SearchAsync(string term, int lineNumber, CancellationToken ct = default);
    Task<Bunker?> GetByMaterialAsync(int materialId, int lineNumber, CancellationToken ct = default);
    Task<int> CreateAsync(Bunker bunker, CancellationToken ct = default);
    Task UpdateAsync(Bunker bunker, CancellationToken ct = default);
    Task UpdateCalibrationAsync(int bunkerId, decimal humidity, decimal minDose, decimal accuracy, CancellationToken ct = default);
    Task SetActiveAsync(int bunkerId, bool isActive, CancellationToken ct = default);
    Task SetComponentAsync(int bunkerId, int componentId, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий компонентов/материалов
/// </summary>
public interface IComponentRepository
{
    Task<Component?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Component>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Component>> GetActiveAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Component>> GetByTypeAsync(ComponentType type, CancellationToken ct = default);
    Task<IReadOnlyList<Component>> SearchAsync(string term, CancellationToken ct = default);
    Task SetActiveAsync(int componentId, bool isActive, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий пользователей
/// </summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<User>> GetActiveAsync(CancellationToken ct = default);
    Task<IReadOnlyList<User>> GetByRoleAsync(string role, CancellationToken ct = default);
    Task<IReadOnlyList<User>> SearchAsync(string term, CancellationToken ct = default);
    Task SetActiveAsync(int userId, bool isActive, CancellationToken ct = default);
    Task<int> CreateAsync(User user, CancellationToken ct = default);
    Task UpdateAsync(User user, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий клиентов
/// </summary>
public interface IClientRepository
{
    Task<Client?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Client?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task<IReadOnlyList<Client>> SearchAsync(string term, CancellationToken ct = default);
    Task SetActiveAsync(int clientId, bool isActive, CancellationToken ct = default);
    Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Client>> GetActiveAsync(CancellationToken ct = default);
    Task<int> CreateAsync(Client client, CancellationToken ct = default);
    Task UpdateAsync(Client client, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий автомобилей
/// </summary>
public interface ICarRepository
{
    Task<Car?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Car>> GetByClientAsync(int clientId, CancellationToken ct = default);
    Task<IReadOnlyList<Car>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Car>> SearchAsync(string term, CancellationToken ct = default);
    Task SetActiveAsync(int carId, bool isActive, CancellationToken ct = default);
    Task<int> CreateAsync(Car car, CancellationToken ct = default);
    Task UpdateAsync(Car car, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий продукции
/// </summary>
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Product>> SearchAsync(string term, CancellationToken ct = default);
    Task<int> CreateAsync(Product product, CancellationToken ct = default);
    Task UpdateAsync(Product product, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<ProductLayer>> GetLayersAsync(int productId, CancellationToken ct = default);
    Task<int> AddLayerAsync(ProductLayer layer, CancellationToken ct = default);
    Task DeleteLayerAsync(int layerId, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий категорий рецептов
/// </summary>
public interface IRecipeCategoryRepository
{
    Task<RecipeCategory?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<RecipeCategory>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<RecipeCategory>> SearchAsync(string term, CancellationToken ct = default);
    Task<int> CreateAsync(RecipeCategory category, CancellationToken ct = default);
    Task UpdateAsync(RecipeCategory category, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий настроек времени рецептов
/// </summary>
public interface IRecipeTimeSettingsRepository
{
    Task<RecipeTimeSettings?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<RecipeTimeSettings>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<RecipeTimeSettings>> SearchAsync(string term, CancellationToken ct = default);
    Task<int> CreateAsync(RecipeTimeSettings settings, CancellationToken ct = default);
    Task UpdateAsync(RecipeTimeSettings settings, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий наборов затворов смесителя
/// </summary>
public interface IRecipeMixerSetRepository
{
    Task<RecipeMixerSet?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<RecipeMixerSet>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<RecipeMixerSet>> SearchAsync(string term, CancellationToken ct = default);
    Task<int> CreateAsync(RecipeMixerSet mixerSet, CancellationToken ct = default);
    Task UpdateAsync(RecipeMixerSet mixerSet, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий дозаторов
/// </summary>
public interface IDoserRepository
{
    Task<Doser?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Doser>> GetAllAsync(CancellationToken ct = default);
    Task<int> CreateAsync(Doser doser, CancellationToken ct = default);
    Task UpdateAsync(Doser doser, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий смесителей
/// </summary>
public interface IMixerRepository
{
    Task<Mixer?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Mixer>> GetAllAsync(CancellationToken ct = default);
    Task<int> CreateAsync(Mixer mixer, CancellationToken ct = default);
    Task UpdateAsync(Mixer mixer, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий настроек
/// </summary>
public interface ISettingsRepository
{
    Task<string?> GetAsync(string key, int lineNumber, CancellationToken ct = default);
    Task SetAsync(string key, string value, int lineNumber, CancellationToken ct = default);
    Task<IReadOnlyList<KeyValuePair<string, string>>> GetAllAsync(int lineNumber, CancellationToken ct = default);
    Task<IReadOnlyList<KeyValuePair<string, string>>> SearchAsync(string term, int lineNumber, CancellationToken ct = default);
    Task DeleteAsync(string key, int lineNumber, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий моточасов
/// </summary>
public interface IMotoHourRepository
{
    Task RecordAsync(int mechanismType, int mechanismNumber, decimal hours, CancellationToken ct = default);
    Task<IReadOnlyList<MotoHourRecord>> GetByMechanismAsync(int mechanismType, int mechanismNumber, DateTime? from = null, DateTime? to = null, CancellationToken ct = default);
    Task<IReadOnlyList<MotoHourRecord>> GetByTypeAsync(int mechanismType, DateTime? from = null, DateTime? to = null, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<MotoHourRecord>> GetAllAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default);
}

public record MotoHourRecord(int Id, int MechanismType, int MechanismNumber, decimal Hours, DateTime RecordedAt);

/// <summary>
/// Репозиторий журнала событий
/// </summary>
public interface IEventLogRepository
{
    Task LogAsync(int eventType, int eventLevel, string message, int? mechanismType = null, int? mechanismNumber = null, string? details = null, int? applicationId = null, int? userId = null, CancellationToken ct = default);
    Task<IReadOnlyList<EventLogRecord>> GetAsync(DateTime? from = null, DateTime? to = null, int? applicationId = null, int? level = null, CancellationToken ct = default);
    Task<IReadOnlyList<EventLogRecord>> SearchAsync(string term, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public record EventLogRecord(long Id, int EventType, int EventLevel, int? MechanismType, int? MechanismNumber, string Message, string? Details, int? ApplicationId, int? UserId, DateTime RecordedAt);

/// <summary>
/// Репозиторий журнала аварий
/// </summary>
public interface IAlarmLogRepository
{
    Task RaiseAsync(int mechanismType, int mechanismNumber, int alarmCode, int alarmLevel, string message, CancellationToken ct = default);
    Task ClearAsync(long alarmId, CancellationToken ct = default);
    Task AcknowledgeAsync(long alarmId, int userId, CancellationToken ct = default);
    Task<IReadOnlyList<AlarmLogRecord>> GetActiveAsync(CancellationToken ct = default);
    Task<IReadOnlyList<AlarmLogRecord>> GetAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default);
    Task<IReadOnlyList<AlarmLogRecord>> SearchAsync(string term, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public record AlarmLogRecord(long Id, int MechanismType, int MechanismNumber, int AlarmCode, int AlarmLevel, string Message, DateTime RaisedAt, DateTime? ClearedAt, int? AcknowledgedBy, DateTime? AcknowledgedAt);

/// <summary>
/// Репозиторий журнала расхода
/// </summary>
public interface IConsumptionLogRepository
{
    Task LogAsync(int bunkerNumber, int materialId, decimal weightKg, int? applicationId = null, int? batchNumber = null, CancellationToken ct = default);
    Task<IReadOnlyList<ConsumptionLogRecord>> GetByBunkerAsync(int bunkerNumber, DateTime? from = null, DateTime? to = null, CancellationToken ct = default);
    Task<IReadOnlyList<ConsumptionLogRecord>> GetByApplicationAsync(int applicationId, CancellationToken ct = default);
    Task<IReadOnlyList<ConsumptionLogRecord>> SearchAsync(int? materialId = null, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public record ConsumptionLogRecord(long Id, int BunkerNumber, int MaterialId, decimal WeightKg, int? ApplicationId, int? BatchNumber, DateTime RecordedAt);

/// <summary>
/// Репозиторий лицензий
/// </summary>
public interface ILicenseRepository
{
    Task<LicenseInfo?> GetCurrentAsync(CancellationToken ct = default);
    Task<int> CreateAsync(LicenseInfo license, CancellationToken ct = default);
    Task UpdateAsync(LicenseInfo license, CancellationToken ct = default);
    Task DeactivateAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LicenseInfo>> SearchAsync(string term, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий панелей
/// </summary>
public interface IPanelRepository
{
    Task<Panel?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Panel>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Panel>> SearchAsync(string term, CancellationToken ct = default);
    Task<int> CreateAsync(Panel panel, CancellationToken ct = default);
    Task UpdateAsync(Panel panel, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий архивных рецептов
/// </summary>
public interface IArchiveRecipeRepository
{
    Task<IReadOnlyList<Recipe>> GetByRecipeIdAsync(int recipeId, CancellationToken ct = default);
    Task<int> CreateAsync(Recipe recipe, int oldId, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий истории рецептов
/// </summary>
public interface IHistoryRecipeRepository
{
    Task<IReadOnlyList<Recipe>> GetByOldIdAsync(int oldId, int startIndex, int count, CancellationToken ct = default);
    Task<int> GetCountAsync(int oldId, CancellationToken ct = default);
    Task<int> CreateAsync(Recipe recipe, int userId, string hash, CancellationToken ct = default);
}

/// <summary>
/// Репозиторий отчётов
/// </summary>
public interface IReportRepository
{
    Task<ConsumptionReport> GetConsumptionReportAsync(DateTime from, DateTime to, int? lineNumber = null, CancellationToken ct = default);
    Task<ApplicationReport> GetApplicationReportAsync(int applicationId, CancellationToken ct = default);
    Task<BunkerConsumptionReport> GetBunkerConsumptionReportAsync(int bunkerNumber, DateTime from, DateTime to, CancellationToken ct = default);
}

/// <summary>
/// Клиент ПЛК
/// </summary>
public interface IPlcClient
{
    Task ConnectAsync(CancellationToken ct = default);
    Task DisconnectAsync();
    Task<ushort[]> ReadHoldingRegistersAsync(ushort startAddress, ushort count, CancellationToken ct = default);
    Task WriteSingleRegisterAsync(ushort address, ushort value, CancellationToken ct = default);
    Task WriteVariableAsync(string variableName, object value, CancellationToken ct = default);
    Task WriteMultipleRegistersAsync(ushort startAddress, ushort[] values, CancellationToken ct = default);
    int GetIntValue(string name);
    uint GetUIntValue(string name);
    float GetFloatValue(string name);
    bool GetBoolValue(string name);
    ushort[] GetArrayValue(string name);
    bool IsConnected { get; }
    event Action<bool> ConnectionChanged;
    event Action<ushort[], ushort> RegistersUpdated;
}

/// <summary>
/// Сервис уведомлений
/// </summary>
public interface INotificationService
{
    Task SendAlarmAsync(AlarmNotification notification, CancellationToken ct = default);
    Task SendInfoAsync(InfoNotification notification, CancellationToken ct = default);
    Task SendTelegramAsync(string message, CancellationToken ct = default);
}

public record AlarmNotification(int MechanismType, int MechanismNumber, int AlarmCode, string Message, DateTime Timestamp);
public record InfoNotification(string Title, string Message, DateTime Timestamp);

/// <summary>
/// Сервис лицензий
/// </summary>
public interface ILicenseService
{
    Task<LicenseValidationResult> ValidateAsync(string serialNumber, string hardwareId, CancellationToken ct = default);
    Task<LicenseInfo?> GetCurrentLicenseAsync(CancellationToken ct = default);
    Task<bool> ActivateAsync(string serialNumber, CancellationToken ct = default);
    Task DeactivateAsync(CancellationToken ct = default);
}

public record LicenseValidationResult(bool IsValid, LicenseInfo? License, string? ErrorMessage);

/// <summary>
/// Сервис настроек
/// </summary>
public interface ISettingsService
{
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default) where T : class;
    Task SetAsync<T>(string key, T value, CancellationToken ct = default) where T : class;
    Task<LineConfiguration> GetLineConfigurationAsync(int lineNumber, CancellationToken ct = default);
}

public record LineConfiguration(int LineNumber, string Name, PlcEndpoint PlcEndpoint, DatabaseConfig Database, Dictionary<string, object> Settings);
public record DatabaseConfig(string ConnectionString, int MaxPoolSize);

/// <summary>
/// Сервис моточасов
/// </summary>
public interface IMotoHourService
{
    Task RecordMotoHoursAsync(int mechanismType, int mechanismNumber, TimeSpan duration, CancellationToken ct = default);
    Task<MotoHoursReport> GetMotoHoursReportAsync(int? mechanismType = null, DateTime? from = null, DateTime? to = null, CancellationToken ct = default);
}

public record MotoHoursReport(Dictionary<int, Dictionary<int, TimeSpan>> MechanismHours);

/// <summary>
/// Unit of Work для транзакций
/// </summary>
public interface IUnitOfWork : IDisposable
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitTransactionAsync(CancellationToken ct = default);
    Task RollbackTransactionAsync(CancellationToken ct = default);
}
