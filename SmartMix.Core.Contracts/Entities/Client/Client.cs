namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Справочник клиентов (заказчиков).
/// </summary>
public class Client : BaseEntity
{
    private Client() { }

    /// <summary>
    /// Создает нового клиента.
    /// </summary>
    public Client(string name, string address)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Address = address ?? string.Empty;
    }

    /// <summary>
    /// Адрес клиента.
    /// </summary>
    public string Address { get; private set; }

    #region Domain Methods

    /// <summary>
    /// Обновляет данные клиента. Инкапсулирует логику изменения.
    /// </summary>
    public void Update(string name, string address)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Address = address ?? string.Empty;
    }

    #endregion
}