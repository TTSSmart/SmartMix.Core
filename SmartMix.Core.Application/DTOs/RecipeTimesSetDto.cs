namespace SmartMix.Core.Application.DTOs
{
    /// <summary>
    /// DTO для передачи данных о наборе времен.
    /// </summary>
    public record RecipeTimesSetDto(
        int Id,
        string Name,
        int MixTime,
        IReadOnlyList<int> DosersTimes,

        // Вычисляемое свойство, заполняется репозиторием через LEFT JOIN
        bool IsUsed
    );
}
