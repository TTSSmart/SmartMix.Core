namespace SmartMix.Desktop.ApiClient.Models;

/// <summary>
/// Обёртка ответа SmartMix.Core.API. Зеркалит серверный <c>ApiResponse&lt;T&gt;</c>.
/// </summary>
public sealed record ApiResponse<T>
{
    public bool Success { get; init; }

    public T? Data { get; init; }

    public string? ErrorMessage { get; init; }

    public string? ErrorCode { get; init; }

    public static ApiResponse<T> Ok(T data) => new() { Success = true, Data = data };

    public static ApiResponse<T> Fail(string errorMessage, string? errorCode = null) =>
        new() { Success = false, ErrorMessage = errorMessage, ErrorCode = errorCode };
}
