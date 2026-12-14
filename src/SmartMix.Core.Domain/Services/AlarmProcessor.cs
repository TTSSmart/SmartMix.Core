using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.Entities.Mechanisms;
using SmartMix.Core.Domain.ValueObjects;
using SmartMix.Core.Domain.Enums;
using SmartMix.Core.Domain.Events;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Services;

/// <summary>
/// Процессор алармов и аварий
/// </summary>
public class AlarmProcessor
{
    private readonly IDomainEventPublisher _eventPublisher;
    private readonly Dictionary<int, AlarmState> _activeAlarms = new();
    private readonly AlarmConfiguration _config;

    public AlarmProcessor(IDomainEventPublisher eventPublisher, AlarmConfiguration? config = null)
    {
        _eventPublisher = eventPublisher;
        _config = config ?? new AlarmConfiguration();
    }

    /// <summary>
    /// Проверить состояние механизма и сгенерировать алармы при необходимости
    /// </summary>
    public void ProcessMechanism(Mechanism mechanism)
    {
        var alarms = new List<AlarmInfo>();

        if (!mechanism.IsEnabled)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.MechanismDisabled,
                Level = AlarmLevel.Warning,
                Message = $"Механизм {mechanism.Name} ({mechanism.Number}) отключен"
            });
        }

        alarms.AddRange(CheckSpecificAlarms(mechanism));

        var key = GetAlarmKey(mechanism);
        if (!_activeAlarms.TryGetValue(key, out var state))
        {
            state = new AlarmState { MechanismKey = key };
            _activeAlarms[key] = state;
        }

        foreach (var alarm in alarms)
        {
            if (!state.ActiveAlarms.ContainsKey(alarm.Code))
            {
                state.ActiveAlarms[alarm.Code] = alarm;
                state.ActiveAlarms[alarm.Code].RaisedAt = DateTime.UtcNow;

                _eventPublisher.Publish(new AlarmRaisedEvent
                {
                    MechanismType = (int)mechanism.Type,
                    MechanismNumber = mechanism.Number,
                    Alarm = alarm,
                    Timestamp = DateTime.UtcNow
                });
            }
            else
            {
                state.ActiveAlarms[alarm.Code].LastOccurredAt = DateTime.UtcNow;
                state.ActiveAlarms[alarm.Code].Count++;
            }
        }

        var toRemove = state.ActiveAlarms.Keys
            .Where(code => !alarms.Any(a => a.Code == code))
            .ToList();

        foreach (var code in toRemove)
        {
            var clearedAlarm = state.ActiveAlarms[code];
            state.ActiveAlarms.Remove(code);

            _eventPublisher.Publish(new AlarmClearedEvent
            {
                MechanismType = (int)mechanism.Type,
                MechanismNumber = mechanism.Number,
                AlarmCode = (int)code,
                Duration = DateTime.UtcNow - clearedAlarm.RaisedAt,
                Timestamp = DateTime.UtcNow
            });
        }
    }

    private List<AlarmInfo> CheckSpecificAlarms(Mechanism mechanism)
    {
        var alarms = new List<AlarmInfo>();

        switch (mechanism)
        {
            case Doser doser:
                alarms.AddRange(CheckDoserAlarms(doser));
                break;
            case Mixer mixer:
                alarms.AddRange(CheckMixerAlarms(mixer));
                break;
            case Skip skip:
                alarms.AddRange(CheckSkipAlarms(skip));
                break;
            case Accumulator acc:
                alarms.AddRange(CheckAccumulatorAlarms(acc));
                break;
            case BunkerMechanism bunker:
                alarms.AddRange(CheckBunkerAlarms(bunker));
                break;
            case Viber viber:
                alarms.AddRange(CheckViberAlarms(viber));
                break;
            case Valve valve:
                alarms.AddRange(CheckValveAlarms(valve));
                break;
            case TransportLine line:
                alarms.AddRange(CheckTransportLineAlarms(line));
                break;
            case Compressor comp:
                alarms.AddRange(CheckCompressorAlarms(comp));
                break;
            case Switch sw:
                alarms.AddRange(CheckSwitchAlarms(sw));
                break;
            case Kubel kubel:
                alarms.AddRange(CheckKubelAlarms(kubel));
                break;
        }

        return alarms;
    }

    private List<AlarmInfo> CheckDoserAlarms(Doser doser)
    {
        var alarms = new List<AlarmInfo>();
        var state = doser.State;
        var config = doser.Config;

        if (doser.IsInAlarm)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.DoserError,
                Level = AlarmLevel.Critical,
                Message = $"Дозатор {doser.Number}: код ошибки {state.ErrorCode}"
            });
        }

        if (state.Status == DoserStatus.Error)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.DoserFault,
                Level = AlarmLevel.Critical,
                Message = $"Дозатор {doser.Number} в аварийном состоянии"
            });
        }

        if (state.CurrentWeight > config.MaxWeight)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.DoserOverweight,
                Level = AlarmLevel.Warning,
                Message = $"Дозатор {doser.Number}: перевес {state.CurrentWeight} > {config.MaxWeight}"
            });
        }

        if (state.NeedWash)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.DoserNeedWash,
                Level = AlarmLevel.Info,
                Message = $"Дозатор {doser.Number} требует промывки"
            });
        }

        return alarms;
    }

    private List<AlarmInfo> CheckMixerAlarms(Mixer mixer)
    {
        var alarms = new List<AlarmInfo>();
        var state = mixer.State;
        var config = mixer.Config;

        if (state.ErrorCode != 0)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.MixerError,
                Level = AlarmLevel.Critical,
                Message = $"Смеситель {mixer.Number}: код ошибки {state.ErrorCode}"
            });
        }

        if (state.MotorCurrent > config.MaxCurrent.Kilograms)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.MixerOvercurrent,
                Level = AlarmLevel.Critical,
                Message = $"Смеситель {mixer.Number}: переток {state.MotorCurrent}A > {config.MaxCurrent.Kilograms}A"
            });
        }

        if (state.NeedWash)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.MixerNeedWash,
                Level = AlarmLevel.Info,
                Message = $"Смеситель {mixer.Number} требует промывки"
            });
        }

        return alarms;
    }

    private List<AlarmInfo> CheckSkipAlarms(Skip skip)
    {
        var alarms = new List<AlarmInfo>();
        var state = skip.State;

        if (state.ErrorCode != 0)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.SkipError,
                Level = AlarmLevel.Critical,
                Message = $"Скип {skip.Number}: код ошибки {state.ErrorCode}"
            });
        }

        if (state.CurrentWeight > skip.MaxWeight)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.SkipOverweight,
                Level = AlarmLevel.Warning,
                Message = $"Скип {skip.Number}: перевес {state.CurrentWeight} > {skip.MaxWeight}"
            });
        }

        return alarms;
    }

    private List<AlarmInfo> CheckAccumulatorAlarms(Accumulator acc)
    {
        var alarms = new List<AlarmInfo>();
        var state = acc.State;

        if (state.ErrorCode != 0)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.AccumulatorError,
                Level = AlarmLevel.Critical,
                Message = $"Накопитель {acc.Number}: код ошибки {state.ErrorCode}"
            });
        }

        return alarms;
    }

    private List<AlarmInfo> CheckBunkerAlarms(BunkerMechanism bunker)
    {
        var alarms = new List<AlarmInfo>();
        var state = bunker.State;
        var config = bunker.Config;

        if (state.IsInAlarm)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.BunkerAlarm,
                Level = AlarmLevel.Warning,
                Message = $"Бункер {bunker.BunkerNumber}: {state.AlarmMessage}"
            });
        }

        if (state.HighLevel)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.BunkerHighLevel,
                Level = AlarmLevel.Warning,
                Message = $"Бункер {bunker.BunkerNumber}: верхний уровень"
            });
        }

        if (state.LowLevel)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.BunkerLowLevel,
                Level = AlarmLevel.Info,
                Message = $"Бункер {bunker.BunkerNumber}: нижний уровень (пустой)"
            });
        }

        return alarms;
    }

    private List<AlarmInfo> CheckViberAlarms(Viber viber) => new();
    private List<AlarmInfo> CheckValveAlarms(Valve valve)
    {
        var alarms = new List<AlarmInfo>();
        if (valve.State.IsInAlarm)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.ValveAlarm,
                Level = AlarmLevel.Warning,
                Message = $"Клапан {valve.Number} в аварии"
            });
        }
        return alarms;
    }

    private List<AlarmInfo> CheckTransportLineAlarms(TransportLine line) => new();
    private List<AlarmInfo> CheckCompressorAlarms(Compressor comp)
    {
        var alarms = new List<AlarmInfo>();
        if (comp.State.IsLowPressure)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.LowPressure,
                Level = AlarmLevel.Critical,
                Message = $"Компрессор {comp.Number}: низкое давление"
            });
        }
        return alarms;
    }
    private List<AlarmInfo> CheckSwitchAlarms(Switch sw) => new();
    private List<AlarmInfo> CheckKubelAlarms(Kubel kubel)
    {
        var alarms = new List<AlarmInfo>();
        if (kubel.State.ErrorCode != 0)
        {
            alarms.Add(new AlarmInfo
            {
                Code = AlarmCode.KubelError,
                Level = AlarmLevel.Critical,
                Message = $"Кюбель {kubel.Number}: код ошибки {kubel.State.ErrorCode}"
            });
        }
        return alarms;
    }

    private int GetAlarmKey(Mechanism m) => (int)m.Type * 100 + m.Number;

    public IReadOnlyDictionary<int, AlarmState> GetActiveAlarms() => _activeAlarms;

    public void AcknowledgeAlarm(int mechanismKey, AlarmCode code, int userId)
    {
        if (_activeAlarms.TryGetValue(mechanismKey, out var state) &&
            state.ActiveAlarms.TryGetValue(code, out var alarm))
        {
            alarm.AcknowledgedBy = userId;
            alarm.AcknowledgedAt = DateTime.UtcNow;

            _eventPublisher.Publish(new AlarmAcknowledgedEvent
            {
                MechanismKey = mechanismKey,
                AlarmCode = (int)code,
                UserId = userId,
                Timestamp = DateTime.UtcNow
            });
        }
    }
}

[DataContract]
public class AlarmState
{
    [DataMember] public int MechanismKey { get; set; }
    [DataMember] public Dictionary<AlarmCode, AlarmInfo> ActiveAlarms { get; set; } = new();
}

[DataContract]
public class AlarmInfo
{
    [DataMember] public AlarmCode Code { get; set; }
    [DataMember] public AlarmLevel Level { get; set; }
    [DataMember] public string Message { get; set; } = string.Empty;
    [DataMember] public DateTime RaisedAt { get; set; }
    [DataMember] public DateTime LastOccurredAt { get; set; }
    [DataMember] public int Count { get; set; } = 1;
    [DataMember] public int? AcknowledgedBy { get; set; }
    [DataMember] public DateTime? AcknowledgedAt { get; set; }
}

[DataContract]
public class AlarmConfiguration
{
    [DataMember] public bool EnableDoserOverweightCheck { get; set; } = true;
    [DataMember] public bool EnableMixerOvercurrentCheck { get; set; } = true;
    [DataMember] public bool EnableBunkerLevelCheck { get; set; } = true;
    [DataMember] public bool EnableCompressorPressureCheck { get; set; } = true;
    [DataMember] public TimeSpan AlarmAutoClearDelay { get; set; } = TimeSpan.FromMinutes(5);
}

public enum AlarmCode
{
    None = 0,
    MechanismDisabled = 100,
    DoserError = 200,
    DoserFault = 201,
    DoserOverweight = 202,
    DoserNeedWash = 203,
    MixerError = 300,
    MixerOvercurrent = 301,
    MixerNeedWash = 302,
    SkipError = 400,
    SkipOverweight = 401,
    AccumulatorError = 500,
    BunkerAlarm = 600,
    BunkerHighLevel = 601,
    BunkerLowLevel = 602,
    ValveAlarm = 700,
    LowPressure = 800,
    KubelError = 900
}

public enum AlarmLevel
{
    Info = 1,
    Warning = 2,
    Critical = 3,
    Emergency = 4
}
