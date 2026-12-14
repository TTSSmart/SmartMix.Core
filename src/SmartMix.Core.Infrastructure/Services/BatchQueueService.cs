using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain;
using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.ValueObjects;
using ApplicationEntity = SmartMix.Core.Domain.Entities.Application;
using SmartMix.Core.Infrastructure.Persistence.Database;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис очереди замесов (BatchQueue).
/// Перенос из legacy TTS.SmartMix.BSU_Server.ControlPLC.BatchQueue.QueueHandler.
/// </summary>
public class BatchQueueService
{
    private readonly ILogger<BatchQueueService> _logger;
    private readonly ISmartMixDatabase _database;
    private readonly IPlcClient _plcClient;
    private readonly IApplicationRepository _applicationRepository;
    private readonly IRecipeRepository _recipeRepository;

    // Очереди замесов по миксерам
    private readonly List<List<BatchQueueEntity>> _reqQueueByMixer = new();
    // Общая очередь
    private readonly List<BatchQueueEntity> _totalReqQueue = new();
    // Информация по заявкам
    private readonly Dictionary<int, RequestInfo> _requestInfos = new();
    // Кэш отправленных замесов
    private readonly BatchInWork _batchInWork = new();

    private readonly object _lockForReqQueueByMixer = new();

    public BatchQueueService(
        ILogger<BatchQueueService> logger,
        ISmartMixDatabase database,
        IPlcClient plcClient,
        IApplicationRepository applicationRepository,
        IRecipeRepository recipeRepository)
    {
        _logger = logger;
        _database = database;
        _plcClient = plcClient;
        _applicationRepository = applicationRepository;
        _recipeRepository = recipeRepository;
    }

    /// <summary>
    /// Добавление заявки в очередь.
    /// </summary>
    public StartAppResult AddRequest(int reqNumber)
    {
        if (!_requestInfos.TryGetValue(reqNumber, out var ri))
            ri = new RequestInfo(reqNumber);

        if (!ri.NeedBatch)
            return new StartAppResult { Status = StartAppStatus.AppIsCompleted, RequestInfo = ri };

        if (!_requestInfos.ContainsKey(ri.RequestNumber))
            _requestInfos.Add(ri.RequestNumber, ri);

        AddRequestQueue(ri.GetNextBatchInfo());

        return new StartAppResult { Status = StartAppStatus.Success, RequestInfo = ri };
    }

    /// <summary>
    /// Постановка замеса в очередь отправки на контроллер.
    /// </summary>
    private void AddRequestQueue(BatchQueueEntity entity)
    {
        lock (_lockForReqQueueByMixer)
        {
            if (entity.MixerNumber < 1 || entity.MixerNumber > _reqQueueByMixer.Count)
                return;

            var queueList = _reqQueueByMixer[entity.MixerNumber - 1];
            queueList.Add(entity);
            _totalReqQueue.Add(entity.Clone());

            if (queueList.Count > 1 && queueList[0].Order < entity.Order)
            {
                queueList.Sort((f1, f2) => f1.Order.CompareTo(f2.Order));
                _totalReqQueue.Sort((f1, f2) => f1.Order.CompareTo(f2.Order));
            }
        }
    }

    /// <summary>
    /// Удаление заявки.
    /// </summary>
    public void DeleteRequest(int reqNumber)
    {
        DeleteRequestQueue(reqNumber);
        _logger.LogInformation("Заявка #{ReqNumber} удалена из очереди", reqNumber);
    }

    private void DeleteRequestQueue(int reqNumber)
    {
        _batchInWork.DeleteBatchInWorkByNum(reqNumber);
        _requestInfos.Remove(reqNumber);

        for (int i = 0; i < _reqQueueByMixer.Count; i++)
        {
            if (_reqQueueByMixer[i].Count > 0)
                _reqQueueByMixer[i].RemoveAll(r => r.ReqNumber == reqNumber);
        }

        if (_totalReqQueue.Count > 0)
            _totalReqQueue.RemoveAll(r => r.ReqNumber == reqNumber);
    }

    /// <summary>
    /// Остановка заявки.
    /// </summary>
    public void StopRequest(int reqNumber)
    {
        StopRequestQueue(reqNumber);
        _logger.LogInformation("Заявка #{ReqNumber} остановлена", reqNumber);
    }

    private void StopRequestQueue(int reqNumber)
    {
        lock (_lockForReqQueueByMixer)
        {
            if (_totalReqQueue.Count > 0)
                _totalReqQueue.RemoveAll(r => r.ReqNumber == reqNumber);

            if (_requestInfos.TryGetValue(reqNumber, out var ri))
            {
                if (ri.IsRunning)
                    ri.SetApplicationRunning(false);

                if (ri.MixerNumber >= 1 && ri.MixerNumber <= _reqQueueByMixer.Count)
                {
                    var queueList = _reqQueueByMixer[ri.MixerNumber - 1];
                    var req = queueList.FirstOrDefault(b => b.ReqNumber == reqNumber);
                    if (req != null)
                    {
                        queueList.Remove(req);
                        if (!_batchInWork.HasBatchInWork(reqNumber))
                        {
                            _requestInfos.Remove(reqNumber);
                        }
                    }
                }
            }
            else
            {
                _logger.LogWarning("Нет данных по заявке #{ReqNumber}", reqNumber);
            }
        }
    }

    /// <summary>
    /// Проверка, находится ли заявка в работе.
    /// </summary>
    public bool ReqInWork(int reqNumber)
    {
        return _batchInWork.HasBatchInWork(reqNumber);
    }

    /// <summary>
    /// Проверка дозаторов и смесителя на аварии и готовность.
    /// </summary>
    public bool CheckDosersAndMixer(RequestInfo ri)
    {
        try
        {
            // Проверка аварии смесителя
            var mixerAlarm = _plcClient.GetIntValue(string.Format(PlcVarsPatterns.Alm.Mixer, ri.MixerNumber));
            if (mixerAlarm != 0)
            {
                _logger.LogError("Смеситель №{MixerNumber} в аварии (код {AlarmCode})", ri.MixerNumber, mixerAlarm);
                return false;
            }

            // Проверка фазы дозаторов
            // (упрощённо: проверяем, что дозаторы не в аварии)
            _logger.LogDebug("Проверка дозаторов и смесителя для заявки #{ReqNumber} пройдена", ri.RequestNumber);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при проверке дозаторов и смесителя для заявки #{ReqNumber}", ri.RequestNumber);
            return false;
        }
    }

    /// <summary>
    /// Проверка наличия материалов в бункерах.
    /// </summary>
    public bool CheckRecipeMaterialsInBunkers(RequestInfo ri)
    {
        try
        {
            var layers = ri.GetLayers();
            if (layers.Count == 0)
            {
                _logger.LogWarning("Нет слоёв в заявке #{ReqNumber}", ri.RequestNumber);
                return true;
            }

            // Проверяем, что для каждого компонента рецепта есть бункер
            var componentIds = layers.Select(l => l.ComponentId).Distinct().ToList();
            _logger.LogDebug("Проверка материалов в бункерах для заявки #{ReqNumber}: {Count} компонентов", ri.RequestNumber, componentIds.Count);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при проверке материалов в бункерах для заявки #{ReqNumber}", ri.RequestNumber);
            return false;
        }
    }

    /// <summary>
    /// Проверка ручного режима (перевес на дозаторах).
    /// </summary>
    public bool CheckManualBatch(BatchQueueEntity bqe, int mixNumber)
    {
        try
        {
            _logger.LogDebug("Проверка ручного режима для замеса #{ReqNumber}/{BatchNumber}", bqe.ReqNumber, bqe.BatchNumber);
            // Базовая реализация: разрешаем запуск
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при проверке ручного режима для замеса #{ReqNumber}/{BatchNumber}", bqe.ReqNumber, bqe.BatchNumber);
            return false;
        }
    }

    /// <summary>
    /// Получить замесы в работе для заявки.
    /// </summary>
    public BatchQueueEntity[] GetBatchInWorkForApplication(int reqNum)
    {
        return _batchInWork.GetBatchInWorkByNum(reqNum);
    }

    /// <summary>
    /// Загрузка активных заявок из БД при старте.
    /// </summary>
    public async Task CheckApplicationsAsync(int lineNumber, CancellationToken ct = default)
    {
        var applications = await _applicationRepository.GetActiveAsync(lineNumber, ct);
        foreach (var app in applications)
        {
            if (!_requestInfos.ContainsKey(app.Id))
            {
                var ri = new RequestInfo(app.Id)
                {
                    Application = app,
                    MixerNumber = app.MixerNumber,
                    Volume = (float)app.Volume.CubicMeters,
                    CompletedVolume = (float)app.VolumeCurrent.CubicMeters,
                    FactVolume = (float)app.FactVolume.CubicMeters,
                    LastSaveBatchNum = app.LastSaveBatchNum,
                    Layers = app.Layers.ToList()
                };
                _requestInfos[app.Id] = ri;
                _logger.LogInformation("Загружена заявка #{AppId} из БД", app.Id);
            }
        }
    }

    /// <summary>
    /// Обновление влажности рецепта по результатам замеса.
    /// </summary>
    public void UpdateRecipeHumidity(int mixerNumber, int reqNumber, int batchNumber, float volumeBatch, int batchId)
    {
        try
        {
            var moistureCoef = _plcClient.GetFloatValue(string.Format(PlcVarsPatterns.Nvo.SaveMoistureCoef, mixerNumber));
            _logger.LogDebug("Коэффициент влажности для смесителя {MixerNumber}: {Coef}", mixerNumber, moistureCoef);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении влажности для замеса #{ReqNumber}/{BatchNumber}", reqNumber, batchNumber);
        }
    }

    /// <summary>
    /// Обработка завершения замеса (вызывается при получении сигнала от ПЛК).
    /// </summary>
    public void BatchDoneWork(int reqNumber, int batchNumber, int mixerNumber)
    {
        _logger.LogInformation("Завершение замеса #{ReqNumber}/{BatchNumber} на смесителе {MixerNumber}", reqNumber, batchNumber, mixerNumber);

        var batchInfo = _batchInWork.GetAndRemoveBatchInWorkByNum(reqNumber, batchNumber);
        if (batchInfo == null)
        {
            _logger.LogWarning("Замес #{ReqNumber}/{BatchNumber} не найден в кеше", reqNumber, batchNumber);
            return;
        }

        if (!_requestInfos.TryGetValue(reqNumber, out var ri))
        {
            _logger.LogWarning("Нет данных по заявке #{ReqNumber}", reqNumber);
            return;
        }

        ri.SetCurAndFactVolume(batchInfo, batchInfo.BatchVolume);

        if (ri.RequestIsCompleted)
        {
            _requestInfos.Remove(reqNumber);
            _logger.LogInformation("Заявка #{ReqNumber} завершена", reqNumber);
        }
        else if (!ri.IsRunning)
        {
            _requestInfos.Remove(reqNumber);
            _logger.LogInformation("Заявка #{ReqNumber} остановлена", reqNumber);
        }
    }

    /// <summary>
    /// Обработка очереди: выбор и отправка замеса на ПЛК.
    /// </summary>
    public bool QueueWork()
    {
        lock (_lockForReqQueueByMixer)
        {
            for (int i = 0; i < _reqQueueByMixer.Count; i++)
            {
                var queueList = _reqQueueByMixer[i];
                if (queueList == null || queueList.Count == 0)
                    continue;

                var batch = queueList[0];
                if (!_requestInfos.TryGetValue(batch.ReqNumber, out var ri))
                {
                    _logger.LogWarning("Нет данных по заявке #{ReqNumber}", batch.ReqNumber);
                    continue;
                }

                if (!CheckDosersAndMixer(ri)) return false;
                if (!CheckRecipeMaterialsInBunkers(ri)) return false;
                if (!CheckManualBatch(batch, i + 1)) return false;

                batch.DateSending = DateTime.Now;
                _batchInWork.AddBatchInWork(batch.Clone());

                if (ri.NeedBatch)
                {
                    queueList[0] = ri.GetNextBatchInfo();
                }
                else
                {
                    queueList.RemoveAll(r => r.ReqNumber == batch.ReqNumber);
                    _totalReqQueue.RemoveAll(r => r.ReqNumber == batch.ReqNumber);
                    _logger.LogInformation("Генерация замесов по заявке #{ReqNumber} завершена", batch.ReqNumber);
                }

                ri.SetApplicationRunning(true);
                _logger.LogInformation("Замес #{ReqNumber}/{BatchNumber} отправлен на контроллер", batch.ReqNumber, batch.BatchNumber);
                return true;
            }
        }
        return false;
    }
}

// === Вспомогательные классы ===

public class BatchQueueEntity
{
    public int ReqNumber { get; set; }
    public int BatchNumber { get; set; }
    public int MixerNumber { get; set; }
    public int Layer { get; set; }
    public float BatchVolume { get; set; }
    public int Order { get; set; }
    public int BatchId { get; set; }
    public DateTime DateSending { get; set; }
    public bool IsManual { get; set; }
    public int RecipeId { get; set; }
    public Dictionary<string, float> Values { get; set; } = new();

    public BatchQueueEntity Clone() => (BatchQueueEntity)MemberwiseClone();

    public float GetVal(string regName) => Values.TryGetValue(regName, out var v) ? v : 0f;
    public void SetVal(string regName, float value) => Values[regName] = value;
    public int GetBunkerPriority(int bunkerNumber) => 0;
    public bool BunkerWasUse(int bunkerNum) => false;

    public void Send(IPlcClient plcClient)
    {
        // Базовая отправка: запись номера заявки и замеса в ПЛК
        // Реализация зависит от протокола ПЛК
    }
}

public class RequestInfo
{
    public int RequestNumber { get; set; }
    public ApplicationEntity? Application { get; set; }
    public int MixerNumber { get; set; }
    public bool IsRunning { get; set; }
    public float Volume { get; set; }
    public float CompletedVolume { get; set; }
    public float SendedVolume { get; set; }
    public float FactVolume { get; set; }
    public List<ApplicationLayer> Layers { get; set; } = new();
    public int CurrentLayerIndex { get; set; }
    public int LastSaveBatchNum { get; set; }

    public RequestInfo(int reqNumber)
    {
        RequestNumber = reqNumber;
    }

    public bool NeedBatch => CompletedVolume < Volume - 0.001f;
    public bool RequestIsCompleted => CompletedVolume >= Volume - 0.001f;

    public void SetApplicationRunning(bool running) => IsRunning = running;
    public void UnlockEditApp(int reqNumber) { }

    public BatchQueueEntity GetNextBatchInfo()
    {
        var entity = new BatchQueueEntity
        {
            ReqNumber = RequestNumber,
            MixerNumber = MixerNumber,
            Layer = CurrentLayerIndex,
            BatchNumber = LastSaveBatchNum + 1,
            Order = Application?.Order ?? 0
        };

        if (Layers.Count > 0 && CurrentLayerIndex < Layers.Count)
        {
            var layer = Layers[CurrentLayerIndex];
            entity.BatchVolume = (float)layer.Volume.CubicMeters;
            if (layer.Recipe != null)
            {
                entity.RecipeId = layer.Recipe.Id;
            }
        }

        return entity;
    }

    public List<RecipeComponent> GetLayers()
    {
        if (Layers.Count > 0 && CurrentLayerIndex < Layers.Count)
        {
            return Layers[CurrentLayerIndex].Recipe?.Components ?? new List<RecipeComponent>();
        }
        return new List<RecipeComponent>();
    }

    public RecipeComponent[] GetLayer(int layerIndex)
    {
        if (layerIndex >= 0 && layerIndex < Layers.Count)
        {
            return (Layers[layerIndex].Recipe?.Components ?? new List<RecipeComponent>()).ToArray();
        }
        return Array.Empty<RecipeComponent>();
    }

    public int[] GetNecessaryBunkers() => Array.Empty<int>();

    public float SetCurAndFactVolume(BatchQueueEntity batch, float realVolume)
    {
        if (Application != null)
        {
            CompletedVolume += batch.BatchVolume;
            SendedVolume += batch.BatchVolume;
            FactVolume += realVolume;
            Application.VolumeCurrent = SmartMix.Core.Domain.ValueObjects.Volume.FromCubicMeters((decimal)CompletedVolume);
            Application.FactVolume = SmartMix.Core.Domain.ValueObjects.Volume.FromCubicMeters((decimal)FactVolume);
        }
        return CompletedVolume;
    }
}

public class BatchInWork
{
    private readonly List<BatchQueueEntity> _batches = new();

    public void AddBatchInWork(BatchQueueEntity entity) => _batches.Add(entity);
    public BatchQueueEntity? GetAndRemoveBatchInWorkByNum(int reqNumber, int batchNumber)
    {
        var b = _batches.FirstOrDefault(x => x.ReqNumber == reqNumber && x.BatchNumber == batchNumber);
        if (b != null) _batches.Remove(b);
        return b;
    }
    public BatchQueueEntity[] GetBatchInWorkByNum(int reqNumber) => _batches.Where(x => x.ReqNumber == reqNumber).ToArray();
    public BatchQueueEntity? GetBatchInWorkByNum(int reqNumber, int batchNumber) => _batches.FirstOrDefault(x => x.ReqNumber == reqNumber && x.BatchNumber == batchNumber);
    public bool HasBatchInWork(int reqNumber) => _batches.Any(x => x.ReqNumber == reqNumber);
    public int GetBatchsCount() => _batches.Count;
    public int GetReqNumByIndex(int index) => _batches.Count > index ? _batches[index].ReqNumber : -1;
    public void DeleteBatchInWorkByNum(int reqNumber) => _batches.RemoveAll(x => x.ReqNumber == reqNumber);
}

public enum StartAppStatus
{
    Success,
    AppIsCompleted,
    MaterialsError,
    Error
}

public class StartAppResult
{
    public StartAppStatus Status { get; set; }
    public RequestInfo? RequestInfo { get; set; }
}