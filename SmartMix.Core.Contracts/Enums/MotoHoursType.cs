namespace SmartMix.Core.Domain.Enums
{
    public enum MotoHoursType
    {
        /// <summary>Механизмы запускаемые по VALVE_CMD</summary>
        Valve,

        /// <summary>Механизмы запускаемые по VIBR_CMD</summary>
        Vibr,

        /// <summary>Механизмы запускаемые по START_CMD</summary>
        Start,

        /// <summary>Концевики: подсчет количества включений</summary>
        Trailer,

        /// <summary>Концевики (Работающие по Sensor_st)Ж Подсчет количества включений</summary>
        SensorTrailer,

        /// <summary>Концевики (Работающие по Start_st): Подсчет количества включений (Смесители, компрессоры)</summary>
        StartTrailer,

        /// <summary>Концевики (Работающие по nvoVIBR_CMD): Подсчет количества включений (Вибраторы, аэраторы)</summary>
        VibrTrailer,
    }
}
