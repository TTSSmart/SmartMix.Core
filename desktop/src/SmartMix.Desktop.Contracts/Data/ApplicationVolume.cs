using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace BSU.API.Data
{
    [DataContract]
    public class ApplicationVolume
    {
        /// <summary>

        /// </summary>
        [DataMember(IsRequired = true)]
        public int MixerNumber { get; set; }
        /// <summary>

        /// </summary>
        [DataMember(IsRequired = true)]
        public float VolumeBatch { get; set; }
        /// <summary>

        /// </summary>
        [DataMember(IsRequired = true)]
        public bool LastBatchFlagVolume { get; set; }
    }
}
