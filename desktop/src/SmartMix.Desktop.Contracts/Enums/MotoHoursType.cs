namespace BSU.API.Data.MotoHour
{
    using System.Runtime.Serialization;

    /// <summary>Указывает на тип способа учёта моточасов  </summary>
    [DataContract]
    public enum MotoHoursType
    {
        /// <summary>Механизмы запускаемые по VALVE_CMD</summary>
        [EnumMember]
        Valve,

        /// <summary>Механизмы запускаемые по VIBR_CMD</summary>
        [EnumMember]
        Vibr,

        /// <summary>Механизмы запускаемые по START_CMD</summary>
        [EnumMember]
        Start,

        /// <summary>Концевики: подсчет количества включений</summary>
        [EnumMember]
        Trailer,

        /// <summary>Концевики (Работающие по Sensor_st)Ж Подсчет количества включений</summary>
        [EnumMember]
        SensorTrailer,

        /// <summary>Концевики (Работающие по Start_st): Подсчет количества включений (Смесители, компрессоры)</summary>
        [EnumMember]
        StartTrailer,

        /// <summary>Концевики (Работающие по nvoVIBR_CMD): Подсчет количества включений (Вибраторы, аэраторы)</summary>
        [EnumMember]
        VibrTrailer,
    }
}
