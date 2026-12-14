using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain;
using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.Enums;
using SmartMix.Core.Domain.Entities.Mechanisms;
using SmartMix.Core.Domain.ValueObjects;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис механики: опрос ПЛК, обновление состояний, аварии, моточасы.
/// Перенос из legacy TTS.SmartMix.BSU_Server.MechanicsHandler.
/// </summary>
public class MechanicsService
{
    private readonly ILogger<MechanicsService> _logger;
    private readonly IPlcClient _plcClient;
    private readonly IMotoHourRepository _motoHourRepository;
    private readonly IAlarmLogRepository _alarmLogRepository;
    private readonly IEventLogRepository _eventLogRepository;

    // Состояния механизмов
    private readonly Dictionary<int, DoserState> _doserStates = new();
    private readonly Dictionary<int, MixerState> _mixerStates = new();

    public MechanicsService(
        ILogger<MechanicsService> logger,
        IPlcClient plcClient,
        IMotoHourRepository motoHourRepository,
        IAlarmLogRepository alarmLogRepository,
        IEventLogRepository eventLogRepository)
    {
        _logger = logger;
        _plcClient = plcClient;
        _motoHourRepository = motoHourRepository;
        _alarmLogRepository = alarmLogRepository;
        _eventLogRepository = eventLogRepository;
    }

    /// <summary>
    /// Обновление состояний всех механизмов из регистров ПЛК.
    /// </summary>
    public void UpdateMechanicsState(int mixerCount, int doserCount, int bunkerCount)
    {
        try
        {
            // Обновление состояний дозаторов
            for (int i = 1; i <= doserCount; i++)
            {
                UpdateDoserState(i);
            }

            // Обновление состояний смесителей
            for (int i = 1; i <= mixerCount; i++)
            {
                UpdateMixerState(i);
            }

            // Проверка аварий
            CheckAlarms(mixerCount, doserCount);

            _logger.LogDebug("Состояния механизмов обновлены");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении состояний механизмов");
        }
    }

    /// <summary>
    /// Обновление состояния дозатора.
    /// </summary>
    private void UpdateDoserState(int doserNumber)
    {
        try
        {
            var phase = _plcClient.GetIntValue(string.Format(PlcVarsPatterns.Nci.DoserBatchPhase, doserNumber));
            var currentWeight = _plcClient.GetFloatValue(string.Format(PlcVarsPatterns.Nvo.DoserCurrentWeight, doserNumber));
            var targetWeight = _plcClient.GetFloatValue(string.Format(PlcVarsPatterns.Nvo.DoserTargetWeight, doserNumber));
            var errorCode = _plcClient.GetIntValue(string.Format(PlcVarsPatterns.Nvo.DoserErrorCode, doserNumber));

            var state = new DoserState
            {
                Status = (DoserStatus)phase,
                BatchPhase = phase,
                CurrentWeight = MaterialWeight.FromKg((decimal)currentWeight),
                TargetWeight = MaterialWeight.FromKg((decimal)targetWeight),
                ErrorCode = errorCode
            };

            _doserStates[doserNumber] = state;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении состояния дозатора {DoserNumber}", doserNumber);
        }
    }

    /// <summary>
    /// Обновление состояния смесителя.
    /// </summary>
    private void UpdateMixerState(int mixerNumber)
    {
        try
        {
            var phase = _plcClient.GetIntValue(string.Format(PlcVarsPatterns.Nci.MixerBatchPhase, mixerNumber));
            var currentVolume = _plcClient.GetFloatValue(string.Format(PlcVarsPatterns.Nvo.MixerCurrentVolume, mixerNumber));
            var currentWeight = _plcClient.GetFloatValue(string.Format(PlcVarsPatterns.Nvo.MixerCurrentWeight, mixerNumber));
            var moisture = _plcClient.GetFloatValue(string.Format(PlcVarsPatterns.Nvo.MixerMoisture, mixerNumber));
            var errorCode = _plcClient.GetIntValue(string.Format(PlcVarsPatterns.Nvo.MixerErrorCode, mixerNumber));
            var motorCurrent = _plcClient.GetFloatValue(string.Format(PlcVarsPatterns.Nvo.MixerMotorCurrent, mixerNumber));
            var motoHours = _plcClient.GetIntValue(string.Format(PlcVarsPatterns.Nvo.MixerMotoHours, mixerNumber));

            var state = new MixerState
            {
                Status = (MixerStatus)phase,
                BatchPhase = phase,
                CurrentVolume = Volume.FromCubicMeters((decimal)currentVolume),
                CurrentWeight = MaterialWeight.FromKg((decimal)currentWeight),
                CurrentMoisture = Moisture.FromPercent((decimal)moisture),
                ErrorCode = errorCode,
                MotorCurrent = (decimal)motorCurrent,
                MotoHours = motoHours
            };

            _mixerStates[mixerNumber] = state;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении состояния смесителя {MixerNumber}", mixerNumber);
        }
    }

    /// <summary>
    /// Проверка аварий механизмов.
    /// </summary>
    public void CheckAlarms(int mixerCount, int doserCount)
    {
        try
        {
            // Проверка аварий смесителей
            for (int i = 1; i <= mixerCount; i++)
            {
                var alarmCode = _plcClient.GetIntValue(string.Format(PlcVarsPatterns.Alm.Mixer, i));
                if (alarmCode != 0)
                {
                    _logger.LogWarning("Авария смесителя {MixerNumber}: код {AlarmCode}", i, alarmCode);
                    _alarmLogRepository.RaiseAsync((int)MechanicsType.Mixer, i, alarmCode, 1, $"Авария смесителя {i}", CancellationToken.None).Wait();
                }
            }

            // Проверка аварий дозаторов
            for (int i = 1; i <= doserCount; i++)
            {
                var alarmCode = _plcClient.GetIntValue(string.Format(PlcVarsPatterns.Alm.Doser, i));
                if (alarmCode != 0)
                {
                    _logger.LogWarning("Авария дозатора {DoserNumber}: код {AlarmCode}", i, alarmCode);
                    _alarmLogRepository.RaiseAsync((int)MechanicsType.Doser, i, alarmCode, 1, $"Авария дозатора {i}", CancellationToken.None).Wait();
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при проверке аварий");
        }
    }

    /// <summary>
    /// Запись моточасов.
    /// </summary>
    public void RecordMotoHours(int mixerCount, TimeSpan duration)
    {
        try
        {
            for (int i = 1; i <= mixerCount; i++)
            {
                var motoHours = _plcClient.GetIntValue(string.Format(PlcVarsPatterns.Nvo.MixerMotoHours, i));
                _motoHourRepository.RecordAsync((int)MechanicsType.Mixer, i, motoHours, CancellationToken.None).Wait();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при записи моточасов");
        }
    }

    /// <summary>
    /// Получить состояние дозатора.
    /// </summary>
    public DoserState? GetDoserState(int doserNumber) => _doserStates.TryGetValue(doserNumber, out var s) ? s : null;

    /// <summary>
    /// Получить состояние смесителя.
    /// </summary>
    public MixerState? GetMixerState(int mixerNumber) => _mixerStates.TryGetValue(mixerNumber, out var s) ? s : null;
}

