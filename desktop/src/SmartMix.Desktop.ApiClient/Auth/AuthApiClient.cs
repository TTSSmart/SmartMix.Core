using SmartMix.Desktop.ApiClient.Http;
using SmartMix.Desktop.ApiClient.Models;

namespace SmartMix.Desktop.ApiClient.Auth;

public sealed class AuthApiClient : SmartMixApiClientBase, IAuthApiClient
{
    public AuthApiClient(HttpClient http) : base(http)
    {
    }

    public Task<ApiResponse<AuthenticateResponse>> LoginAsync(AuthenticateRequest request, CancellationToken ct = default) =>
        PostAsync<AuthenticateRequest, AuthenticateResponse>("api/v1/auth/login", request, ct);
}
