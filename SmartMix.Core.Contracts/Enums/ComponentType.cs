namespace SmartMix.Core.Domain.Enums;

/// <summary>
/// Тип компонента (соответствует таблице type_comp в БД).
/// </summary>
public enum ComponentType
{
    ImFineGravel = 1,   // ИМ мелкогравийный
    ImLargeGravel = 2,  // ИМ крупногравийный
    Cement = 3,         // Цемент
    Water = 4,          // Вода
    Chemical = 5,       // ХД (Химическая добавка)
    Pigment = 6,        // Пигмент
    WaterShlam = 7      // Шлам
}