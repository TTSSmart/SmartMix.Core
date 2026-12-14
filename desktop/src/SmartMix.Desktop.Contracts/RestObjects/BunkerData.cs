namespace BSU.API.Data.RestObjects
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    /// <summary>
    /// Представляет класс описания информации о дозирующем бункере.
    /// Клиент ведет учёт расхода материалов в своей системе. 
    /// Так как мы не можем предоставить данные, сколько именно было отдозировано с каждого затвора, а все данные по компоненту в l1_batch_mats лежат только на одном из бункеров, 
    /// то программист клиента будет делить весь расход материала на участвующие бункера (UID), зная сколько затворов работало фактически (Bunkers[]).
    /// Программист знает, что расход материала по факту будет ориентировочным.
    /// </summary>
    /// <remarks>
    /// 1. В таблицу l1_batch_mats добавляем данные только о дозирующих бункерах, при этом если в процессе выполнения заявки в режиме Полуавтомат/Ручной меняется состав дозирующих бункеров, то этого не будет видно.
    /// </remarks>
    [DataContract]
    public class BunkerData
    {
        /// <summary>
        /// Внешний уникальный номер бункера (по согласованию с клиентом).
        /// </summary>
        /// <value>Для однозатворного бункера значение будет совпадать </value>
        [DataMember]
        public int UID { get; set; }

        /// <summary>
        /// Набор номеров бункеров SCADA.
        /// </summary>
        [DataMember]
        public int[] Bunkers { get; set; }

        /// <summary>
        /// Приводит объект типа <see cref="KeyValuePair{TKey, TValue}"/> к объекту типа <see cref="BunkerData"/>.
        /// </summary>
        /// <param name="kvp">Входная пара значений, где ключом является внешний номер бункера UID, а значением - коллекция номеров бункеров SCADA.</param>
        /// <returns></returns>
        public static BunkerData ConvertFrom(KeyValuePair<int, List<int>> kvp)
        {
            return new BunkerData()
            {
                UID = kvp.Key,
                Bunkers = kvp.Value.ToArray()
            };
        }
    }
}
