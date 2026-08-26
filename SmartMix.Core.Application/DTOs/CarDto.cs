namespace SmartMix.Core.Application.DTOs;

/// <summary>
/// DTO для передачи данных о машине в UI или API.
/// </summary>
public record CarDto(
    int Id,
    string Name,       // Гос. номер
    string Model,
    string Driver,
    float Volume,
    int? OldId         // Ссылка на архив/1С
);