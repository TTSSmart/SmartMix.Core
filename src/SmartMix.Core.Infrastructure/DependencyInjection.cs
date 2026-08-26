using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Infrastructure.Persistence;
using SmartMix.Core.Infrastructure.Persistence.Repositories;
using SmartMix.Core.Infrastructure.Persistence.Database;
using SmartMix.Core.Infrastructure.Logging;
using SmartMix.Core.Infrastructure.Configuration;
using SmartMix.Core.Infrastructure.Services;
using SmartMix.Core.Infrastructure.PLC;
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

        // PLC
        services.AddSingleton<ModbusTcpClient>();
        services.AddSingleton<IPlcClient, ModbusTcpClientWrapper>();
        services.AddSingleton<IPlcRegisterMapParser, CsvRegisterMapParser>();

        // Services
        services.AddScoped<ILicenseService, LicenseService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<IMotoHourService, MotoHourService>();

        // Logging
        services.AddSingleton<ILogger, SerilogLogger>();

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