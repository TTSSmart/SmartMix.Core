namespace SmartMix.Core.Application.DTOs;

/// <summary>
/// DTO для передачи данных о клиенте в UI или API.
/// </summary>
public record ClientDto(
    int Id,
    string Name,
    string Address,
    int? OldId // Ссылка на архив/1С
);