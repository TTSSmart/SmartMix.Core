using System.ComponentModel;

namespace SmartMix.Core.Infrastructure.Plc.Enums;

public enum VariableType
{
    [Description("INT|UINT|WORD")] Int,
    [Description("DINT|UDINT|DWORD")] Uint,
    [Description("REAL")] Float,
    [Description("BOOL")] Bool,
    [Description("ARRAY")] Array
}

public enum VariableAccessLevel
{
    [Description("R")] Read,
    [Description("RW")] ReadWrite
}
