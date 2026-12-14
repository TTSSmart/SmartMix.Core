using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Infrastructure.Persistence;
using SmartMix.Core.Infrastructure.Persistence.Repositories;
using SmartMix.Core.Infrastructure.Persistence.Database;
using SmartMix.Core.Infrastructure.Persistence.Migrations;
using SmartMix.Core.Infrastructure.Logging;
using SmartMix.Core.Infrastructure.Configuration;
using SmartMix.Core.Infrastructure.Services;
using SmartMix.Core.Infrastructure.Plc;
using Serilog;

namespace SmartMix.Core.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Configuration
        services.Configure<PlcOptions>(configuration.GetSection(PlcOptions.SectionName));
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
        services.Configure<LoggingOptions>(configuration.GetSection(LoggingOptions.SectionName));
        services.Configure<LineOptions>(configuration.GetSection(LineOptions.SectionName));
        services.Configure<LicenseOptions>(configuration.GetSection(LicenseOptions.SectionName));

        services.AddOptions<PlcOptions>().ValidateDataAnnotations().ValidateOnStart();
        services.AddOptions<DatabaseOptions>().ValidateDataAnnotations().ValidateOnStart();

        // Serilog
        SerilogConfiguration.ConfigureSerilog(configuration, new HostEnvironment());
        services.AddSerilog();

        // Database
        services.AddSingleton<ISmartMixDatabase, SmartMixDatabase>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Repositories
        services.AddScoped<IApplicationRepository, ApplicationRepository>();
        services.AddScoped<IRecipeRepository, RecipeRepository>();
        services.AddScoped<IBunkerRepository, BunkerRepository>();
        services.AddScoped<IComponentRepository, ComponentRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IReportRepository, ReportRepository>();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<ICarRepository, CarRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ISettingsRepository, SettingsRepository>();
        services.AddScoped<IMotoHourRepository, MotoHourRepository>();
        services.AddScoped<IEventLogRepository, EventLogRepository>();
        services.AddScoped<IAlarmLogRepository, AlarmLogRepository>();
        services.AddScoped<IConsumptionLogRepository, ConsumptionLogRepository>();
        services.AddScoped<IArchiveRecipeRepository, ArchiveRecipeRepository>();
        services.AddScoped<IHistoryRecipeRepository, HistoryRecipeRepository>();
        services.AddScoped<BatchQueueService>();
        services.AddScoped<MechanicsService>();
        services.AddScoped<ConsistencyService>();
        services.AddScoped<LoggingService>();
        services.AddScoped<AutoStartService>();
        services.AddScoped<IntegrationService>();
        services.AddScoped<StockService>();
        services.AddScoped<ReportingService>();
        services.AddScoped<PanelService>();
        services.AddSingleton<LockService>();
        services.AddScoped<ILicenseRepository, LicenseRepository>();
        services.AddScoped<IPanelRepository, PanelRepository>();
        services.AddScoped<IRecipeCategoryRepository, RecipeCategoryRepository>();
        services.AddScoped<IRecipeTimeSettingsRepository, RecipeTimeSettingsRepository>();
        services.AddScoped<IRecipeMixerSetRepository, RecipeMixerSetRepository>();

        // PLC
        services.AddSingleton(sp =>
        {
            var plcOptions = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<PlcOptions>>().Value;
            return new ModbusTcpClient(plcOptions.Host, plcOptions.Port) { UnitId = plcOptions.UnitId };
        });
        services.AddSingleton<IPlcClient, ModbusTcpClientWrapper>();

        // Services
        services.AddScoped<ILicenseService, LicenseService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<TelegramService>();
        services.AddScoped<WebService>();
        services.AddScoped<CleanupService>();
        services.AddScoped<BackupService>();
        services.AddScoped<CleaningCyclogramService>();
        services.AddScoped<SerialNumberService>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<IMotoHourService, MotoHourService>();

        // Migrations
        services.AddMigrations(configuration);

        return services;
    }
}

internal class HostEnvironment : IHostEnvironment
{
    public string EnvironmentName { get; set; } = "Development";
    public string ApplicationName { get; set; } = "SmartMix.Core";
    public string ContentRootPath { get; set; } = Directory.GetCurrentDirectory();
    public IFileProvider ContentRootFileProvider { get; set; } = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(Directory.GetCurrentDirectory());
}