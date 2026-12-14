using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Infrastructure.Configuration;

namespace SmartMix.Core.Infrastructure.Logging;

/// <summary>
/// Настройка Serilog
/// </summary>
public static class SerilogConfiguration
{
    public static void ConfigureSerilog(IConfiguration configuration, IHostEnvironment environment)
    {
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithThreadId()
            .WriteTo.Console()
            .WriteTo.File(
                path: Path.Combine(configuration["Logging:LogPath"] ?? "logs", "smartmix-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: configuration.GetValue<int>("Logging:RetainDays", 30),
                fileSizeLimitBytes: configuration.GetValue<long>("Logging:MaxFileSizeBytes", 100_000_000))
            .CreateLogger();
    }
}

/// <summary>
/// Расширения для настройки логирования
/// </summary>
public static class LoggingExtensions
{
    public static IServiceCollection AddSmartMixLogging(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSerilog();
        services.AddLogging(builder =>
        {
            builder.AddSerilog();
            builder.AddConfiguration(configuration.GetSection("Logging"));
        });

        return services;
    }
}
