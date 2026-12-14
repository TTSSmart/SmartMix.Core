using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace BSU.API.Data.Enums
{

    /// <summary>
    /// Тип завода
    /// </summary>
    [DataContract]
    public enum FactoryType
    {
        /// <summary>
        /// БСУ
        /// </summary>
        [EnumMember]
        ConcreteBatchingPlant,

        /// <summary>
        /// ЗСС
        /// </summary>
        [EnumMember]
        DryMixPlant
    }
}
