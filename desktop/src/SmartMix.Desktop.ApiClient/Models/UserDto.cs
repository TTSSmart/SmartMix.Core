namespace SmartMix.Desktop.ApiClient.Models;

/// <summary>
/// Пользователь, возвращаемый API после авторизации.
/// </summary>
public sealed record UserDto
{
    public int Id { get; init; }

    public string Username { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string Role { get; init; } = string.Empty;

    public bool IsActive { get; init; }

    public List<string> Permissions { get; init; } = new();
}
