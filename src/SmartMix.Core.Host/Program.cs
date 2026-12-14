using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SmartMix.Core.Application;
using Microsoft.Extensions.Options;
using SmartMix.Core.Infrastructure;
using SmartMix.Core.Infrastructure.Configuration;
using SmartMix.Core.Infrastructure.Persistence.TypeHandlers;
using SmartMix.Core.Domain.Services;
using SmartMix.Core.Domain.Events;
using SmartMix.Core.Infrastructure.HostedServices;
using Serilog;

namespace SmartMix.Core;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        // Configuration
        builder.Configuration
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables();

        // Serilog
        builder.Services.AddSerilog((services, config) =>
        {
            config.ReadFrom.Configuration(builder.Configuration)
                  .ReadFrom.Services(services)
                  .Enrich.FromLogContext();
        });

        // Options
        builder.Services.Configure<PlcOptions>(builder.Configuration.GetSection(PlcOptions.SectionName));
        builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection(DatabaseOptions.SectionName));
        builder.Services.Configure<LoggingOptions>(builder.Configuration.GetSection(LoggingOptions.SectionName));
        builder.Services.Configure<LineOptions>(builder.Configuration.GetSection(LineOptions.SectionName));

        // Core Domain Services
        builder.Services.AddSingleton<BatchingOrchestrator>();
        builder.Services.AddSingleton<ConsumptionTracker>();
        builder.Services.AddSingleton<AlarmProcessor>();
        builder.Services.AddSingleton<IDomainEventPublisher, InMemoryDomainEventPublisher>();

        // Infrastructure
        builder.Services.AddInfrastructure(builder.Configuration);

        // Hosted Services
        builder.Services.AddHostedService<PlcPollingHostedService>();
        builder.Services.AddHostedService<AutoStartSignalHostedService>();
        builder.Services.AddHostedService<AlarmMonitoringHostedService>();
        builder.Services.AddHostedService<MotoHourRecordingHostedService>();
        builder.Services.AddHostedService<LicenseMonitoringHostedService>();

        // Register Dapper TypeHandlers for Value Objects
        DapperTypeHandlersRegistration.RegisterAll();

        // Build and run
        var host = builder.Build();

        var logger = host.Services.GetRequiredService<ILogger<Program>>();
        logger.LogInformation("SmartMix.Core starting...");
        logger.LogInformation("Environment: {Environment}", builder.Environment.EnvironmentName);

        await host.RunAsync();
    }
}