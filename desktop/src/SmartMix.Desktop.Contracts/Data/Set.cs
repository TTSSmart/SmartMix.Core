using BSU.API.Data.Reporting;
using System.Runtime.Serialization;

namespace BSU.API.Data
{
    /// <summary>
    /// Набор данных с указанием их общего количества в базе данных. 
    /// </summary>
    /// <typeparam name="TData">Тип данных</typeparam>
    [DataContract]
    public class Set<TData>
    {
        /// <summary>
        /// Создаёт новый экземпляр набора данных
        /// </summary>
        /// <param name="data">Данные</param>
        /// <param name="totalCount">Количество записей этого типа в базе данных</param>
        public Set(TData data, int totalCount)
        {
            Data = data;
            QuantityInDatabase = totalCount;
        }

        /// <summary>Общее количество записей в базе данных</summary>
        [DataMember(IsRequired = true)]
        public int QuantityInDatabase { get; protected set; }

        /// <summary>Набор данных</summary>
        [DataMember(IsRequired = true)]
        public TData Data { get; protected set; }
    }

    [DataContract]
    public class FullEventSet : Set<FullEvent[]>
    {
        public FullEventSet(FullEvent[] data, int quantityInDatabase)
            : base(data, quantityInDatabase)
        {
        }
    }

    [DataContract]
    public class FullSetOfApplicationReports : Set<ApplicationReport[]>
    {
        public FullSetOfApplicationReports(ApplicationReport[] data, int totalCount): base(data, totalCount)
        {
        }
    }
}
