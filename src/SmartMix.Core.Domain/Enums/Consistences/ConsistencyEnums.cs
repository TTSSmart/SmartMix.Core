using System.ComponentModel;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Enums.Consistences;

/// <summary>Формат отображения значения консистенции.</summary>
[DataContract]
public enum ConsistencyDisplay
{
    [Description("ОК"), EnumMember]
    Conus,
    [Description("Марка"), EnumMember]
    Brand
}

/// <summary>Марка подвижности бетонной смеси.</summary>
[DataContract]
public enum ConsistencyType
{
    [Description("П1"), EnumMember] P1 = 0,
    [Description("П2"), EnumMember] P2 = 1,
    [Description("П3"), EnumMember] P3 = 2,
    [Description("П4"), EnumMember] P4 = 3,
    [Description("П5"), EnumMember] P5 = 4,
    [Description("П6"), EnumMember] P6 = 5,
    [Description("SVB"), EnumMember] SVB = 6,
    [Description("None"), EnumMember] None = 7
}
