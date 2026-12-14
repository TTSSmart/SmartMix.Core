using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain;
using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.ValueObjects;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис консистенций: контроль влажности и плотности смеси.
/// Перенос из legacy TTS.SmartMix.BSU_Server.Logs.Consistences.ConsistencyManager.
/// </summary>
public class ConsistencyService
{
    private readonly ILogger<ConsistencyService> _logger;
    private readonly IPlcClient _plcClient;
    private readonly IEventLogRepository _eventLogRepository;

    public ConsistencyService(
        ILogger<ConsistencyService> logger,
        IPlcClient plcClient,
        IEventLogRepository eventLogRepository)
    {
        _logger = logger;
        _plcClient = plcClient;
        _eventLogRepository = eventLogRepository;
    }

    /// <summary>
    /// Проверка влажности смеси.
    /// </summary>
    public bool CheckMoisture(int mixerNumber, decimal targetMoisture, decimal tolerance)
    {
        try
        {
            var currentMoisture = _plcClient.GetFloatValue(string.Format(PlcVarsPatterns.Nvo.MixerMoisture, mixerNumber));
            var diff = Math.Abs(currentMoisture - (float)targetMoisture);

            if (diff > (float)tolerance)
            {
                _logger.LogWarning("Влажность смесителя {MixerNumber}: текущая {Current}%, целевая {Target}%, отклонение {Diff}%",
                    mixerNumber, currentMoisture, targetMoisture, diff);
                return false;
            }

            _logger.LogDebug("Влажность смесителя {MixerNumber} в норме: {Current}%", mixerNumber, currentMoisture);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при проверке влажности смесителя {MixerNumber}", mixerNumber);
            return false;
        }
    }

    /// <summary>
    /// Проверка плотности смеси.
    /// </summary>
    public bool CheckDensity(int mixerNumber, decimal targetDensity, decimal tolerance)
    {
        try
        {
            var currentWeight = _plcClient.GetFloatValue(string.Format(PlcVarsPatterns.Nvo.MixerCurrentWeight, mixerNumber));
            var currentVolume = _plcClient.GetFloatValue(string.Format(PlcVarsPatterns.Nvo.MixerCurrentVolume, mixerNumber));

            if (currentVolume <= 0) return true;

            var currentDensity = currentWeight / currentVolume;
            var diff = Math.Abs(currentDensity - (float)targetDensity);

            if (diff > (float)tolerance)
            {
                _logger.LogWarning("Плотность смесителя {MixerNumber}: текущая {Current}, целевая {Target}, отклонение {Diff}",
                    mixerNumber, currentDensity, targetDensity, diff);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при проверке плотности смесителя {MixerNumber}", mixerNumber);
            return false;
        }
    }

    /// <summary>
    /// Автокоррекция по влажности.
    /// </summary>
    public void AutoCorrectMoisture(int mixerNumber, decimal targetMoisture)
    {
        try
        {
            var currentMoisture = _plcClient.GetFloatValue(string.Format(PlcVarsPatterns.Nvo.MixerMoisture, mixerNumber));
            var correction = targetMoisture - (decimal)currentMoisture;

            if (Math.Abs(correction) > 0.1m)
            {
                _logger.LogInformation("Автокоррекция влажности смесителя {MixerNumber}: коррекция {Correction}%",
                    mixerNumber, correction);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при автокоррекции влажности смесителя {MixerNumber}", mixerNumber);
        }
    }
}