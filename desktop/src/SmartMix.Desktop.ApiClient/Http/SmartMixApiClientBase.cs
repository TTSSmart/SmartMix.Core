using System.Net.Http.Json;
using System.Text.Json;
using SmartMix.Desktop.ApiClient.Models;

namespace SmartMix.Desktop.ApiClient.Http;

/// <summary>
/// Общая логика HTTP-вызовов к SmartMix.Core.API. Сетевые сбои и ответы не в формате
/// <see cref="ApiResponse{T}"/> превращаются в <see cref="ApiResponse{T}.Fail(string, string?)"/>,
/// исключения наружу не выходят.
/// </summary>
public abstract class SmartMixApiClientBase
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    protected SmartMixApiClientBase(HttpClient http)
    {
        Http = http;
    }

    protected HttpClient Http { get; }

    protected async Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(
        string path,
        TRequest request,
        CancellationToken ct)
    {
        try
        {
            using var response = await Http.PostAsJsonAsync(path, request, JsonOptions, ct).ConfigureAwait(false);
            return await ReadAsync<TResponse>(response, ct).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            return ApiResponse<TResponse>.Fail($"Нет связи с сервером: {ex.Message}", "network_error");
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            return ApiResponse<TResponse>.Fail("Сервер не ответил вовремя.", "timeout");
        }
    }

    private static async Task<ApiResponse<T>> ReadAsync<T>(HttpResponseMessage response, CancellationToken ct)
    {
        ApiResponse<T>? body = null;

        try
        {
            body = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(JsonOptions, ct).ConfigureAwait(false);
        }
        catch (JsonException)
        {
        }
        catch (NotSupportedException)
        {
        }

        if (body is not null)
        {
            return body;
        }

        var code = (int)response.StatusCode;
        return ApiResponse<T>.Fail($"Ошибка сервера: HTTP {code} {response.ReasonPhrase}", $"http_{code}");
    }
}
