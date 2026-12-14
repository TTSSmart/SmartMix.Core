using SmartMix.Desktop.ApiClient.Models;

namespace SmartMix.Desktop.ApiClient.Auth;

/// <summary>
/// Авторизация пользователя на сервере SmartMix.
/// </summary>
public interface IAuthApiClient
{
    Task<ApiResponse<AuthenticateResponse>> LoginAsync(AuthenticateRequest request, CancellationToken ct = default);
}
