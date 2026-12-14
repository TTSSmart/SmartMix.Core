namespace SmartMix.Desktop.ApiClient.Models;

/// <summary>
/// Запрос авторизации: <c>POST api/v1/auth/login</c>.
/// </summary>
public sealed record AuthenticateRequest
{
    public string Username { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;
}
