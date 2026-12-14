namespace SmartMix.Desktop.ApiClient.Models;

/// <summary>
/// Результат авторизации. Передаётся в <see cref="ApiResponse{T}.Data"/>.
/// </summary>
public sealed record AuthenticateResponse
{
    public bool Success { get; init; }

    public string? ErrorMessage { get; init; }

    public string? Token { get; init; }

    public UserDto? User { get; init; }
}
