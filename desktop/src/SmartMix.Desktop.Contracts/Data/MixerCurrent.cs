namespace BSU.API.Data
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Класс описания характеристик двигателя смесителя по сенсору, таких как ток двигателя, мощность, etc.
    /// </summary>
    [DataContract]
    public class MixerCurrent
    {
        /// <summary>AI-номер сигнала</summary>
        [DataMember(IsRequired = true)]
        public int AiNumber { get; set; }

        /// <summary>Показание сенсора</summary>
        [DataMember(IsRequired = true)]
        public double Value { get; set; }
    }
}
