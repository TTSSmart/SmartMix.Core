namespace SmartMix.Core.Domain.Entities
{
    /// <summary>
    /// Базовый класс для всех доменных сущностей.
    /// </summary>
    public abstract class BaseEntity
    {
        /// <summary>
        /// Уникальный идентификатор сущности.
        /// Значение <= 0 (например, -1) обычно означает, что сущность еще не сохранена в БД.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Наименование сущности.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Ссылка на идентификатор из внешней системы или архива (например, 1С или старый справочник).
        /// Делаем nullable, так как отсутствие старой ID — это нормальное состояние.
        /// </summary>
        public int? OldId { get; set; }

        /// <summary>
        /// Проверка, является ли сущность новой (еще не сохраненной в БД).
        /// Заменяет магическую константу Constants.NewItemId в логике.
        /// </summary>
        public bool IsNew => Id <= 0;
    }
}
