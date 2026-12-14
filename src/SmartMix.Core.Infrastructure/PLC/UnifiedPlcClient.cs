using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.ValueObjects;
using SmartMix.Core.Infrastructure.Configuration;
using SmartMix.Core.Infrastructure.Plc.Variables;
using SmartMix.Core.Infrastructure.Plc.Enums;
using System.Collections.Concurrent;
using System.IO;
using System.Xml;

namespace SmartMix.Core.Infrastructure.Plc;

/// <summary>
/// Единый клиент ПЛК - объединяет функционал опроса, типизированные переменные, мок-режим
/// </summary>
public sealed class UnifiedPlcClient : IPlcClient, IAsyncDisposable
{
    private readonly ModbusTcpClient _modbusClient;
    private readonly IOptions<PlcOptions> _options;
    private readonly ILogger<UnifiedPlcClient> _logger;

    private readonly ConcurrentDictionary<string, PlcVariable> _variables = new();
    private bool _isPolling;
    private CancellationTokenSource? _pollingCts;

    public event Action<bool>? ConnectionChanged;
    public event Action<ushort[], ushort>? RegistersUpdated;

    public bool IsConnected => _modbusClient.Connected;
    public PlcEndpoint Endpoint => new(_options.Value.Host, _options.Value.Port, _options.Value.UnitId);

    public UnifiedPlcClient(
        ModbusTcpClient modbusClient,
        IOptions<PlcOptions> options,
        ILogger<UnifiedPlcClient> logger)
    {
        _modbusClient = modbusClient;
        _options = options;
        _logger = logger;

        _modbusClient.OnException += (s, e) => _logger.LogError("Modbus exception: {Message}", e.Message);
        _modbusClient.OnResponse += (s, e) => _logger.LogDebug("Modbus response: Function={Function}, DataLength={Length}", e.Function, e.Data.Length);
    }

    /// <summary>
    /// Инициализация: загрузка карты регистров, подключение к ПЛК
    /// </summary>
    public async Task InitializeAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("Initializing PLC client for {Host}:{Port}", _options.Value.Host, _options.Value.Port);

        // Загрузить карту регистров
        // _registerMap = await _registerParser.ParseAsync(_options.Value.RegisterMapCsv, ct);
        // TODO: Реализовать парсер CSV

        // Создать переменные
        CreateVariables();

        // Подключиться
        await ConnectAsync(ct);

        // Запустить опрос
        StartPolling();
    }

    private void CreateVariables()
    {
        var xmlPath = _options.Value.RegisterMapXml;
        if (string.IsNullOrWhiteSpace(xmlPath) || !File.Exists(xmlPath))
        {
            _logger.LogWarning("Register map file not found: {Path}", xmlPath);
            return;
        }

        try
        {
            var doc = new XmlDocument();
            doc.Load(xmlPath);

            var registersNode = doc.SelectSingleNode("//RegistersList");
            if (registersNode == null)
            {
                _logger.LogWarning("RegistersList node not found in {Path}", xmlPath);
                return;
            }

            var lines = registersNode.InnerText
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var rawLine in lines)
            {
                var line = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(';');
                if (parts.Length < 4) continue;

                var type = parts[0].Trim().ToUpperInvariant();
                var name = parts[1].Trim();
                if (string.IsNullOrWhiteSpace(name)) continue;

                if (!ushort.TryParse(parts[2].Trim(), out var address)) continue;

                var access = parts[3].Trim().ToUpperInvariant();

                PlcVariable? variable = type switch
                {
                    "BOOL" or "BIT" => new BoolVariable(name, address, 1, ParseAccess(access), ""),
                    "INT" or "INT16" or "SHORT" or "DINT" or "INT32" or "LONG" => new IntVariable(name, address, ParseAccess(access), ""),
                    "UINT" or "UINT16" or "WORD" or "USHORT" or "UDINT" or "UINT32" or "DWORD" or "ULONG" => new UIntVariable(name, address, ParseAccess(access), ""),
                    "FLOAT" or "REAL" or "SINGLE" or "DOUBLE" => new FloatVariable(name, address, ParseAccess(access), ""),
                    _ when type.StartsWith("ARRAY") => CreateArrayVariable(name, address, type, ParseAccess(access)),
                    _ => null
                };

                if (variable != null)
                {
                    _variables[name] = variable;
                }
            }

            _logger.LogInformation("Created {Count} PLC variables from {Path}", _variables.Count, xmlPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load register map from {Path}", xmlPath);
        }
    }

    private static VariableAccessLevel ParseAccess(string access)
    {
        return access switch
        {
            "R" => VariableAccessLevel.Read,
            "RW" or "W" => VariableAccessLevel.ReadWrite,
            _ => VariableAccessLevel.Read
        };
    }

    private static ArrayVariable? CreateArrayVariable(string name, ushort address, string type, VariableAccessLevel access)
    {
        int size = 1;
        if (type.Contains(':'))
        {
            var sizePart = type.Split(':')[1];
            int.TryParse(sizePart, out size);
        }
        return new ArrayVariable(name, address, (byte)Math.Max(1, size), access, "");
    }

    public async Task ConnectAsync(CancellationToken ct = default)
    {
        var connected = await Task.Run(() => _modbusClient.TryConnect(), ct);

        if (!connected)
        {
            _logger.LogError("Failed to connect to PLC {Host}:{Port}", _options.Value.Host, _options.Value.Port);
            throw new InvalidOperationException($"Failed to connect to PLC {_options.Value.Host}:{_options.Value.Port}");
        }

        _logger.LogInformation("Connected to PLC {Host}:{Port}", _options.Value.Host, _options.Value.Port);
        ConnectionChanged?.Invoke(true);
    }

    public async Task DisconnectAsync()
    {
        StopPolling();
        await Task.Run(() => _modbusClient.Disconnect());
        _logger.LogInformation("Disconnected from PLC");
        ConnectionChanged?.Invoke(false);
    }

    private void StartPolling()
    {
        if (_isPolling) return;

        _isPolling = true;
        _pollingCts = new CancellationTokenSource();

        _ = Task.Run(async () =>
        {
            var interval = TimeSpan.FromMilliseconds(_options.Value.PollIntervalMs);

            while (!_pollingCts.Token.IsCancellationRequested)
            {
                try
                {
                    await PollOnceAsync(_pollingCts.Token);
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during PLC poll");
                }

                try
                {
                    await Task.Delay(interval, _pollingCts.Token);
                }
                catch (OperationCanceledException) { break; }
            }

            _isPolling = false;
        }, _pollingCts.Token);

        _logger.LogInformation("PLC polling started with interval {Interval}ms", _options.Value.PollIntervalMs);
    }

    private void StopPolling()
    {
        _pollingCts?.Cancel();
        _pollingCts?.Dispose();
        _pollingCts = null;
        _logger.LogInformation("PLC polling stopped");
    }

    private async Task PollOnceAsync(CancellationToken ct)
    {
        if (!_modbusClient.Connected) return;

        try
        {
            var options = _options.Value;
            var count = (ushort)(options.EndAddress - options.StartAddress + 1);

            var values = await _modbusClient.ReadHoldingRegistersAsync(options.StartAddress, count, ct);

            // Обновить переменные
            UpdateVariables(values, options.StartAddress);

            RegistersUpdated?.Invoke(values, options.StartAddress);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Poll cycle failed");
        }
    }

    private void UpdateVariables(ushort[] values, ushort startAddress)
    {
        foreach (var (name, variable) in _variables)
        {
            if (variable.Address < startAddress) continue;
            var offset = variable.Address - startAddress;
            if (offset + variable.Size > values.Length) continue;

            var data = new ushort[variable.Size];
            Array.Copy(values, offset, data, 0, variable.Size);
            variable.UpdateFromRaw(data);
        }
    }

    // === IPlcClient Implementation ===

    public async Task<ushort[]> ReadHoldingRegistersAsync(ushort startAddress, ushort count, CancellationToken ct = default)
    {
        return await _modbusClient.ReadHoldingRegistersAsync(startAddress, count, ct);
    }

    public async Task WriteSingleRegisterAsync(ushort address, ushort value, CancellationToken ct = default)
    {
        await _modbusClient.WriteSingleRegisterAsync(address, value, ct);
    }

    public async Task WriteVariableAsync(string variableName, object value, CancellationToken ct = default)
    {
        if (!_variables.TryGetValue(variableName, out var variable))
            throw new KeyNotFoundException($"PLC variable '{variableName}' is not configured.");

        if (variable.AccessLevel == VariableAccessLevel.Read)
            throw new InvalidOperationException($"PLC variable '{variableName}' is read-only.");

        var rawValues = variable.ConvertToRaw(value);
        if (rawValues.Length == 1)
            await _modbusClient.WriteSingleRegisterAsync(variable.Address, rawValues[0], ct);
        else
            await _modbusClient.WriteMultipleRegistersAsync(variable.Address, rawValues, ct);

        variable.UpdateFromRaw(rawValues);
    }

    public async Task WriteMultipleRegistersAsync(ushort startAddress, ushort[] values, CancellationToken ct = default)
    {
        await _modbusClient.WriteMultipleRegistersAsync(startAddress, values, ct);
    }

    // === Typed Variable Access ===

    public T? GetVariable<T>(string name) where T : PlcVariable
    {
        if (_variables.TryGetValue(name, out var variable) && variable is T typed)
            return typed;
        return null;
    }

    public BoolVariable? GetBool(string name) => GetVariable<BoolVariable>(name);
    public IntVariable? GetInt(string name) => GetVariable<IntVariable>(name);
    public UIntVariable? GetUInt(string name) => GetVariable<UIntVariable>(name);
    public FloatVariable? GetFloat(string name) => GetVariable<FloatVariable>(name);
    public ArrayVariable? GetArray(string name) => GetVariable<ArrayVariable>(name);

    // === ITypedPlcClient Implementation ===
    public int GetIntValue(string name)
    {
        var v = GetVariable<IntVariable>(name);
        return v?.Value ?? 0;
    }

    public uint GetUIntValue(string name)
    {
        var v = GetVariable<UIntVariable>(name);
        return v?.Value ?? 0;
    }

    public float GetFloatValue(string name)
    {
        var v = GetVariable<FloatVariable>(name);
        return v?.Value ?? 0f;
    }

    public bool GetBoolValue(string name)
    {
        var v = GetVariable<BoolVariable>(name);
        return v?.Value ?? false;
    }

    public ushort[] GetArrayValue(string name)
    {
        var v = GetVariable<ArrayVariable>(name);
        return v?.Values?.ToArray() ?? Array.Empty<ushort>();
    }

    public bool TryGetVariable(string name, out PlcVariable? variable) => _variables.TryGetValue(name, out variable);

    public IReadOnlyDictionary<string, PlcVariable> GetAllVariables() => _variables;

    // === Subscriptions ===

    public IDisposable Subscribe<T>(string name, Action<T> handler) where T : PlcVariable
    {
        var variable = GetVariable<T>(name);
        if (variable == null)
            throw new ArgumentException($"Variable {name} not found");

        // TODO: Реализовать подписку
        return new EmptyDisposable();
    }

    private sealed class EmptyDisposable : IDisposable
    {
        public void Dispose() { }
    }

    public async ValueTask DisposeAsync()
    {
        StopPolling();
        await DisconnectAsync();
        _modbusClient.Dispose();
    }
}

