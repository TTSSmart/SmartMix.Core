using Microsoft.Extensions.DependencyInjection;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Application.UseCases.Batching;
using SmartMix.Core.Application.UseCases.Recipes;
using SmartMix.Core.Application.UseCases.Bunkers;
using SmartMix.Core.Application.UseCases.Reports;
using SmartMix.Core.Application.UseCases.Users;
using SmartMix.Core.Application.UseCases.Licenses;
using SmartMix.Core.Domain.Services;
using SmartMix.Core.Domain.Events;

namespace SmartMix.Core.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Domain Services
        services.AddSingleton<BatchingOrchestrator>();
        services.AddSingleton<RecipeCalculator>();
        services.AddSingleton<ConsumptionTracker>();
        services.AddSingleton<AlarmProcessor>();
        services.AddSingleton<IDomainEventPublisher, InMemoryDomainEventPublisher>();

        // Use Cases - Batching
        services.AddScoped<StartBatchUseCase>();
        services.AddScoped<DoseMaterialUseCase>();
        services.AddScoped<CompleteBatchUseCase>();
        services.AddScoped<GetBatchStatusUseCase>();

        // Use Cases - Recipes
        services.AddScoped<CreateRecipeUseCase>();
        services.AddScoped<UpdateRecipeUseCase>();
        services.AddScoped<CalculateRecipeMaterialsUseCase>();

        // Use Cases - Bunkers
        services.AddScoped<SetBunkerComponentUseCase>();
        services.AddScoped<ToggleBunkerUseCase>();
        services.AddScoped<CalibrateBunkerUseCase>();

        // Use Cases - Reports
        services.AddScoped<GenerateConsumptionReportUseCase>();
        services.AddScoped<GenerateApplicationProtocolUseCase>();

        // Use Cases - Users
        services.AddScoped<AuthenticateUserUseCase>();
        services.AddScoped<ChangePasswordUseCase>();

        // Use Cases - Licenses
        services.AddScoped<ActivateLicenseUseCase>();
        services.AddScoped<ValidateLicenseUseCase>();

        // MediatR для доменных событий (альтернатива InMemoryDomainEventPublisher)
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        return services;
    }
}