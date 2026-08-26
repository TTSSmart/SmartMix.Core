namespace SmartMix.Core.Domain.Enums
{
    public enum LayerStatus
    {
        /// <summary>
        /// 0 - Ожидает (в очереди)
        /// </summary>
        Wait = 0,

        /// <summary>
        /// 1 - Ожидает подготовки данных
        /// </summary>
        WaitForDosing = 1,

        /// <summary>
        /// 2 - Дозируется
        /// </summary>
        Dosing = 2,

        /// <summary>
        /// 7 - Завершена
        /// </summary>
        Complete = 3
    }
}
