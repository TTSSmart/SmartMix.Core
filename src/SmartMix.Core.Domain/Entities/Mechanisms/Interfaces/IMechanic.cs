using SmartMix.Core.Domain.Enums;
using SmartMix.Core.Domain.ValueObjects;
using System.Collections.Generic;

namespace SmartMix.Core.Domain.Entities.Mechanisms;

/// <summary>
/// Интерфейс механизма
/// </summary>
public interface IMechanic
{
    MechanicsType Type { get; }
    int Number { get; }
    string Name { get; }
    bool IsEnabled { get; }
    bool IsInAlarm { get; }
    string AlarmMessage { get; }
    DateTime LastUpdate { get; }
    void UpdateFromRegisters(RegistersData registers);
    void ValidateConfig();
}

/// <summary>
/// Данные регистров ПЛК
/// </summary>
public class RegistersData
{
    private readonly Dictionary<string, bool> _boolRegisters = new();
    private readonly Dictionary<string, int> _intRegisters = new();
    private readonly Dictionary<string, uint> _uintRegisters = new();
    private readonly Dictionary<string, float> _floatRegisters = new();
    private readonly Dictionary<string, string> _stringRegisters = new();

    public IReadOnlyDictionary<string, bool> BoolRegisters => _boolRegisters;
    public IReadOnlyDictionary<string, int> Int32Registers => _intRegisters;
    public IReadOnlyDictionary<string, uint> UInt32Registers => _uintRegisters;
    public IReadOnlyDictionary<string, float> FloatRegisters => _floatRegisters;
    public IReadOnlyDictionary<string, string> StringRegisters => _stringRegisters;

    /// <summary>
    /// Исходный срез регистров ПЛК и его начальный адрес.
    /// </summary>
    public ushort[] RawValues { get; } = Array.Empty<ushort>();

    /// <summary>
    /// Начальный адрес исходного среза регистров.
    /// </summary>
    public ushort StartAddress { get; }

    public RegistersData()
    {
    }

    public RegistersData(ushort[] values, ushort startAddress)
    {
        RawValues = values ?? Array.Empty<ushort>();
        StartAddress = startAddress;
    }

    public void SetBool(string name, bool value) => _boolRegisters[name] = value;
    public void SetInt(string name, int value) => _intRegisters[name] = value;
    public void SetUInt(string name, uint value) => _uintRegisters[name] = value;
    public void SetFloat(string name, float value) => _floatRegisters[name] = value;
    public void SetString(string name, string value) => _stringRegisters[name] = value;

    public bool GetBool(string name) => _boolRegisters.TryGetValue(name, out var v) && v;
    public int GetInt(string name) => _intRegisters.TryGetValue(name, out var v) ? v : 0;
    public uint GetUInt(string name) => _uintRegisters.TryGetValue(name, out var v) ? v : 0;
    public float GetFloat(string name) => _floatRegisters.TryGetValue(name, out var v) ? v : 0f;
    public string GetString(string name) => _stringRegisters.TryGetValue(name, out var v) ? v : string.Empty;

    public bool TryGetBool(string name, out bool value) => _boolRegisters.TryGetValue(name, out value);
    public bool TryGetInt(string name, out int value) => _intRegisters.TryGetValue(name, out value);
    public bool TryGetUInt(string name, out uint value) => _uintRegisters.TryGetValue(name, out value);
    public bool TryGetFloat(string name, out float value) => _floatRegisters.TryGetValue(name, out value);
}