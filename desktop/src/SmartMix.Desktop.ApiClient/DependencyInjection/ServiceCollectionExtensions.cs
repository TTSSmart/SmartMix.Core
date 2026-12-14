using Microsoft.Extensions.DependencyInjection;
using SmartMix.Desktop.ApiClient.Auth;

namespace SmartMix.Desktop.ApiClient.DependencyInjection;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует REST-клиенты SmartMix.Core.API.
    /// </summary>
    /// <param name="baseAddress">Адрес сервера, например <c>http://server:5000/</c>.</param>
    /// <param name="timeout">Таймаут одного запроса. По умолчанию 30 секунд.</param>
    public static IServiceCollection AddSmartMixApiClient(
        this IServiceCollection services,
        Uri baseAddress,
        TimeSpan? timeout = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(baseAddress);

        services.AddHttpClient<IAuthApiClient, AuthApiClient>(http =>
        {
            http.BaseAddress = baseAddress;
            http.Timeout = timeout ?? TimeSpan.FromSeconds(30);
        });

        return services;
    }
}
