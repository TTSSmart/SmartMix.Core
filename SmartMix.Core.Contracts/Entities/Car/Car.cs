namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Справочник машин (бетоновозов).
/// </summary>
public class Car : BaseEntity
{
    // Приватный конструктор для ORM (Dapper / EF Core)
    private Car() { }

    /// <summary>
    /// Создает новую машину.
    /// </summary>
    /// <param name="carNumber">Гос. регистрационный номер (сохраняется в базовое свойство Name)</param>
    /// <param name="model">Модель машины</param>
    /// <param name="driver">ФИО водителя</param>
    /// <param name="volume">Объём машины, куб.м</param>
    public Car(string carNumber, string model, string driver, float volume)
    {
        Name = carNumber ?? throw new ArgumentNullException(nameof(carNumber));
        Model = model ?? string.Empty;
        Driver = driver ?? string.Empty;
        Volume = volume;
    }

    /// <summary>
    /// Модель машины.
    /// </summary>
    public string Model { get; private set; }

    /// <summary>
    /// ФИО водителя.
    /// </summary>
    public string Driver { get; private set; }

    /// <summary>
    /// Объём машины, куб.м.
    /// </summary>
    public float Volume { get; private set; }

    #region Domain Methods

    /// <summary>
    /// Обновляет данные машины. Инкапсулирует логику изменения, защищая инварианты.
    /// </summary>
    public void Update(string carNumber, string model, string driver, float volume)
    {
        Name = carNumber ?? throw new ArgumentNullException(nameof(carNumber));
        Model = model ?? string.Empty;
        Driver = driver ?? string.Empty;
        Volume = volume;
    }

    public override string ToString() => $"Гос.номер: {Name}, модель: {Model}, объём: {Volume} куб.м.";

    #endregion
}