namespace BSU.API
{
    public interface ICloneable<T>
    {
        /// <summary>
        /// Создать копию объекта
        /// </summary>
        /// <returns>Клон</returns>
        T Clone();
    }
}
