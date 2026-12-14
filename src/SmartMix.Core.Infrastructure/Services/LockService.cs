using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис блокировок: блокировка редактирования рецептов/заявок.
/// Перенос из legacy TTS.SmartMix.BSU_Server.LockManager.
/// </summary>
public class LockService
{
    private readonly ILogger<LockService> _logger;
    private readonly Dictionary<int, LockInfo> _locks = new();
    private readonly object _lock = new();

    public LockService(ILogger<LockService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Заблокировать объект для редактирования.
    /// </summary>
    public bool Lock(int objectId, int userId, string objectType)
    {
        lock (_lock)
        {
            if (_locks.TryGetValue(objectId, out var existing))
            {
                if (existing.UserId != userId)
                {
                    _logger.LogWarning("Объект {ObjectType} #{ObjectId} уже заблокирован пользователем {UserId}", objectType, objectId, existing.UserId);
                    return false;
                }
            }

            _locks[objectId] = new LockInfo { ObjectId = objectId, UserId = userId, ObjectType = objectType, LockedAt = DateTime.UtcNow };
            _logger.LogInformation("Объект {ObjectType} #{ObjectId} заблокирован пользователем {UserId}", objectType, objectId, userId);
            return true;
        }
    }

    /// <summary>
    /// Разблокировать объект.
    /// </summary>
    public bool Unlock(int objectId, int userId)
    {
        lock (_lock)
        {
            if (_locks.TryGetValue(objectId, out var existing))
            {
                if (existing.UserId != userId)
                {
                    _logger.LogWarning("Попытка разблокировать объект {ObjectId} пользователем {UserId}, но заблокирован {LockedBy}", objectId, userId, existing.UserId);
                    return false;
                }

                _locks.Remove(objectId);
                _logger.LogInformation("Объект #{ObjectId} разблокирован пользователем {UserId}", objectId, userId);
                return true;
            }
            return true; // уже разблокирован
        }
    }

    /// <summary>
    /// Проверить, заблокирован ли объект.
    /// </summary>
    public bool IsLocked(int objectId) => _locks.ContainsKey(objectId);

    /// <summary>
    /// Получить информацию о блокировке.
    /// </summary>
    public LockInfo? GetLockInfo(int objectId) => _locks.TryGetValue(objectId, out var info) ? info : null;
}

public class LockInfo
{
    public int ObjectId { get; set; }
    public int UserId { get; set; }
    public string ObjectType { get; set; } = string.Empty;
    public DateTime LockedAt { get; set; }
}